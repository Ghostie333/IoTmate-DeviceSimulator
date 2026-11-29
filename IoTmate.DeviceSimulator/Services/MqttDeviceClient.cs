using IoTmate.DeviceSimulator.Models;
using MQTTnet;
using MQTTnet.Protocol;
using System.Text.Json;

namespace IoTmate.DeviceSimulator.Services
{
    public sealed class MqttDeviceClient : IMqttDeviceClient
    {
        private readonly MqttClientFactory _clientFactory = new();
        private IMqttClient? _client;
        private string _macAddress = string.Empty;

        public bool IsConnected => _client?.IsConnected == true;

        public event EventHandler<MqttConnectionStatusChangedEventArgs>? ConnectionStatusChanged;

        public event EventHandler<RelayCommand>? CommandReceived;

        public async Task ConnectAsync(MqttConnectionOptions options, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (IsConnected)
            {
                return;
            }

            var macAddress = MqttTopics.NormalizeMac(options.MacAddress);
            if (macAddress.Length == 0)
            {
                throw new ArgumentException("MAC musi zawierać 12 cyfr szesnastkowych.", nameof(options));
            }

            if (string.IsNullOrWhiteSpace(options.Host))
            {
                throw new ArgumentException("Adres brokera MQTT jest wymagany.", nameof(options));
            }

            if (options.Port is < 1 or > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(options), "Port MQTT musi być w zakresie 1–65535.");
            }

            if (string.IsNullOrWhiteSpace(options.SecretToken))
            {
                throw new ArgumentException("Token urządzenia jest wymagany.", nameof(options));
            }

            if (_client is not null)
            {
                _client.Dispose();
                _client = null;
            }

            _macAddress = macAddress;
            var client = _clientFactory.CreateMqttClient();
            _client = client;

            client.ApplicationMessageReceivedAsync += HandleIncomingMessageAsync;
            client.ConnectedAsync += _ =>
            {
                OnConnectionStatusChanged(new MqttConnectionStatusChangedEventArgs(true));
                return Task.CompletedTask;
            };
            client.DisconnectedAsync += args =>
            {
                OnConnectionStatusChanged(new MqttConnectionStatusChangedEventArgs(false, args.ReasonString));
                return Task.CompletedTask;
            };

            var optionsBuilder = new MqttClientOptionsBuilder()
                .WithTcpServer(options.Host.Trim(), options.Port)
                .WithCredentials(macAddress, options.SecretToken)
                .WithClientId(macAddress)
                .WithKeepAlivePeriod(TimeSpan.FromSeconds(15))
                .WithWillTopic(MqttTopics.Status(macAddress))
                .WithWillPayload(MqttTopics.OfflinePayload)
                .WithWillRetain(true)
                .WithWillQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce);

            if (options.UseTls)
            {
                optionsBuilder.WithTlsOptions(tlsOptions =>
                {
                    tlsOptions.UseTls();
                    if (options.IgnoreCertificateErrors)
                    {
                        tlsOptions
                            .WithAllowUntrustedCertificates(true)
                            .WithIgnoreCertificateChainErrors(true)
                            .WithIgnoreCertificateRevocationErrors(true)
                            .WithCertificateValidationHandler(_ => true);
                    }
                });
            }

            try
            {
                var result = await client.ConnectAsync(optionsBuilder.Build(), cancellationToken);
                if (result.ResultCode != MqttClientConnectResultCode.Success)
                {
                    throw new InvalidOperationException($"Połączenie MQTT nie powiodło się: {result.ResultCode}.");
                }
            }
            catch
            {
                _client = null;
                client.Dispose();
                throw;
            }
        }

        public async Task DisconnectAsync(CancellationToken cancellationToken = default)
        {
            if (_client is null || !_client.IsConnected)
            {
                return;
            }

            try
            {
                await PublishStatusAsync(_macAddress, false, cancellationToken);
            }
            finally
            {
                if (_client.IsConnected)
                {
                    await _client.DisconnectAsync(new MqttClientDisconnectOptions(), cancellationToken);
                }
            }
        }

        public Task PublishStatusAsync(string macAddress, bool online, CancellationToken cancellationToken = default)
        {
            var message = new MqttApplicationMessageBuilder()
                .WithTopic(MqttTopics.Status(macAddress))
                .WithPayload(online ? MqttTopics.OnlinePayload : MqttTopics.OfflinePayload)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .WithRetainFlag(true)
                .Build();

            return PublishAsync(message, cancellationToken);
        }

        public Task PublishSensorReadingAsync(string macAddress, SensorReading reading, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(reading);

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(MqttTopics.State(macAddress))
                .WithPayload(JsonSerializer.Serialize(reading))
                .WithRetainFlag(false)
                .Build();

            return PublishAsync(message, cancellationToken);
        }

        public Task PublishRelayStateAsync(string macAddress, IReadOnlyList<bool> outletStates, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(outletStates);
            if (outletStates.Count != 4)
            {
                throw new ArgumentException("A power strip must contain exactly four outlet states.", nameof(outletStates));
            }

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(MqttTopics.State(macAddress))
                .WithPayload(JsonSerializer.Serialize(outletStates))
                .WithRetainFlag(true)
                .Build();

            return PublishAsync(message, cancellationToken);
        }

        public async Task SubscribeToCommandsAsync(string macAddress, CancellationToken cancellationToken = default)
        {
            EnsureConnected();

            var options = new MqttClientSubscribeOptionsBuilder()
                .WithTopicFilter(MqttTopics.Command(macAddress), MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            await _client!.SubscribeAsync(options, cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            if (_client is null)
            {
                return;
            }

            var client = _client;
            try
            {
                if (client.IsConnected)
                {
                    await DisconnectAsync();
                }
            }
            finally
            {
                client.Dispose();
                _client = null;
            }
        }

        private void OnConnectionStatusChanged(MqttConnectionStatusChangedEventArgs e)
        {
            ConnectionStatusChanged?.Invoke(this, e);
        }

        private void OnCommandReceived(RelayCommand command)
        {
            CommandReceived?.Invoke(this, command);
        }

        private Task PublishAsync(MqttApplicationMessage message, CancellationToken cancellationToken)
        {
            EnsureConnected();
            return _client!.PublishAsync(message, cancellationToken);
        }

        private void EnsureConnected()
        {
            if (_client is null || !_client.IsConnected)
            {
                throw new InvalidOperationException("Klient MQTT nie jest połączony.");
            }
        }

        private Task HandleIncomingMessageAsync(MqttApplicationMessageReceivedEventArgs args)
        {
            if (args.ApplicationMessage.Topic != MqttTopics.Command(_macAddress))
            {
                return Task.CompletedTask;
            }

            var payload = args.ApplicationMessage.ConvertPayloadToString();
            if (RelayCommand.TryParse(payload, out var command) && command is not null)
            {
                OnCommandReceived(command);
            }

            return Task.CompletedTask;
        }
    }
}
