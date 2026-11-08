using IoTmate.DeviceSimulator.Models;
using MQTTnet;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace IoTmate.DeviceSimulator.Services
{
    public class MqttDeviceClient : IMqttDeviceClient
    {
        public MqttClientFactory ClientFactory { get; } = new();

        public IMqttClient? Client { get; protected set; }

        public bool IsConnected => Client?.IsConnected == true;

        public event EventHandler<MqttConnectionStatusChangedEventArgs>? ConnectionStatusChanged;

        public event EventHandler<RelayCommand>? CommandReceived;

        private string _macAddress = string.Empty;

        public async Task ConnectAsync(MqttConnectionOptions options, CancellationToken cancellationToken = default)
        {
            if (Client is not null && Client.IsConnected)
            {
                return;
            }

            _macAddress = options.MacAddress;
            string topicStatus = $"devices/{_macAddress}/status";

            Client = ClientFactory.CreateMqttClient();

            var factoryOptionsBuilder = new MqttClientOptionsBuilder()
                .WithTcpServer(options.Host, options.Port)
                .WithCredentials(options.MacAddress, options.DeviceSecret)
                .WithClientId($"simulator_{_macAddress}")
                .WithKeepAlivePeriod(TimeSpan.FromSeconds(60))
                .WithWillTopic(topicStatus)
                .WithWillPayload(Encoding.UTF8.GetBytes("{\"online\":false}"))
                .WithWillRetain(true)
                .WithWillQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce);

            if (options.UseTls)
            {
                factoryOptionsBuilder.WithTlsOptions(new MQTTnet.MqttClientTlsOptions
                {
                    UseTls = true,
                    AllowUntrustedCertificates = true,
                    IgnoreCertificateChainErrors = true,
                    IgnoreCertificateRevocationErrors = true,
                    CertificateValidationHandler = _ => true
                });
            }

            Client.ApplicationMessageReceivedAsync += HandleIncomingMessageAsync;
            Client.ConnectedAsync += async args =>
            {
                OnConnectionStatusChanged(new MqttConnectionStatusChangedEventArgs(true));
                await Task.CompletedTask;
            };
            Client.DisconnectedAsync += async args =>
            {
                OnConnectionStatusChanged(new MqttConnectionStatusChangedEventArgs(false));
                await Task.CompletedTask;
            };

            var connectResult = await Client.ConnectAsync(factoryOptionsBuilder.Build(), cancellationToken);
            if (connectResult.ResultCode != MqttClientConnectResultCode.Success)
            {
                throw new InvalidOperationException($"MQTT connection failed with code {connectResult.ResultCode}");
            }
        }

        public async Task DisconnectAsync(CancellationToken cancellationToken = default)
        {
            if (Client is null || !Client.IsConnected)
            {
                return;
            }

            string topicStatus = $"devices/{_macAddress}/status";
            var offlineMessage = new MqttApplicationMessageBuilder()
                .WithTopic(topicStatus)
                .WithPayload("{\"online\":false}")
                .WithRetainFlag(true)
                .Build();

            await Client.PublishAsync(offlineMessage, cancellationToken);
            await Client.DisconnectAsync(new MqttClientDisconnectOptions(), cancellationToken);
        }

        public async Task PublishStatusAsync(string macAddress, bool online, CancellationToken cancellationToken = default)
        {
            if (Client is null || !Client.IsConnected) return;

            string topicStatus = $"devices/{macAddress}/status";
            string payload = online ? "{\"online\":true}" : "{\"online\":false}";

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topicStatus)
                .WithPayload(payload)
                .WithRetainFlag(true)
                .Build();

            await Client.PublishAsync(message, cancellationToken);
        }

        public async Task PublishSensorReadingAsync(string macAddress, SensorReading reading, CancellationToken cancellationToken = default)
        {
            if (Client is null || !Client.IsConnected) return;

            string topicState = $"devices/{macAddress}/state";
            string payload = JsonSerializer.Serialize(reading);

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topicState)
                .WithPayload(payload)
                .WithRetainFlag(false)
                .Build();

            await Client.PublishAsync(message, cancellationToken);
        }

        public async Task PublishRelayStateAsync(string macAddress, IReadOnlyList<bool> outletStates, CancellationToken cancellationToken = default)
        {
            if (Client is null || !Client.IsConnected) return;

            string topicState = $"devices/{macAddress}/state";

            string payload = JsonSerializer.Serialize(outletStates);

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topicState)
                .WithPayload(payload)
                .WithRetainFlag(true)
                .Build();

            await Client.PublishAsync(message, cancellationToken);
        }

        public async Task SubscribeToCommandsAsync(string macAddress, CancellationToken cancellationToken = default)
        {
            if (Client is null || !Client.IsConnected) return;

            string topicCommand = $"devices/{macAddress}/command";
            var subscribeOptions = new MqttClientSubscribeOptionsBuilder()
                .WithTopicFilter(topicCommand, MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            await Client.SubscribeAsync(subscribeOptions, cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            if (Client is not null)
            {
                if (Client.IsConnected)
                {
                    await Client.DisconnectAsync();
                }
                Client.Dispose();
                Client = null;
            }
        }

        protected virtual void OnConnectionStatusChanged(MqttConnectionStatusChangedEventArgs e)
        {
            ConnectionStatusChanged?.Invoke(this, e);
        }

        protected virtual void OnCommandReceived(RelayCommand command)
        {
            CommandReceived?.Invoke(this, command);
        }

        private Task HandleIncomingMessageAsync(MqttApplicationMessageReceivedEventArgs args)
        {
            string topic = args.ApplicationMessage.Topic;
            string payload = args.ApplicationMessage.ConvertPayloadToString();

            if (topic.EndsWith("/command"))
            {
                ParseAndDispatchCommand(payload);
            }

            return Task.CompletedTask;
        }

        private void ParseAndDispatchCommand(string payload)
        {
            bool requestedState;
            string relayPart;

            if (payload.StartsWith("ON_", StringComparison.OrdinalIgnoreCase))
            {
                requestedState = true;
                relayPart = payload[3..];
            }
            else if (payload.StartsWith("OFF_", StringComparison.OrdinalIgnoreCase))
            {
                requestedState = false;
                relayPart = payload[4..];
            }
            else
            {
                return;
            }

            if (relayPart.Length != 1 || !char.IsDigit(relayPart[0]))
            {
                return;
            }

            int outletNum = relayPart[0] - '0';
            if (outletNum >= 1 && outletNum <= 16)
            {
                OnCommandReceived(new RelayCommand(outletNum, requestedState));
            }
        }
    }
}