using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IoTmate.DeviceSimulator.Models;
using IoTmate.DeviceSimulator.Services;

namespace IoTmate.DeviceSimulator.Core
{
    public class SimulatorEngine : IAsyncDisposable
    {
        private static readonly HttpClient HttpClient = new();
        private readonly BackendApiClient _backendApiClient = new(HttpClient);
        private readonly MqttDeviceClient _mqttDeviceClient = new();
        private readonly CancellationTokenSource _lifetimeCts = new();

        private readonly System.Windows.Forms.Timer _sensorTimer = new();
        private readonly System.Windows.Forms.Timer _heartbeatTimer = new();

        private DeviceSession? _session;
        private bool _isPublishingReading;

        public event EventHandler<bool>? ConnectionStatusChanged;
        public event EventHandler<RelayCommand>? CommandReceived;
        public event EventHandler<string>? LogAppended;

        public bool IsConnected => _mqttDeviceClient.IsConnected;
        public DeviceSession? CurrentSession => _session;
        public Func<bool[]>? GetCurrentRelayStatesDelegate { get; set; }
        public Func<(double Temperature, double Humidity)>? GetSensorValuesDelegate { get; set; }

        public SimulatorEngine()
        {
            _mqttDeviceClient.ConnectionStatusChanged += (s, e) => ConnectionStatusChanged?.Invoke(this, e.IsConnected);
            _mqttDeviceClient.CommandReceived += (s, cmd) => CommandReceived?.Invoke(this, cmd);

            _sensorTimer.Tick += SensorTimer_Tick;
            _heartbeatTimer.Tick += HeartbeatTimer_Tick;
        }

        public void ConfigureTimers(int sensorIntervalMs, int heartbeatIntervalMs)
        {
            _sensorTimer.Interval = sensorIntervalMs > 0 ? sensorIntervalMs : 5000;
            _heartbeatTimer.Interval = heartbeatIntervalMs > 0 ? heartbeatIntervalMs : 10000;
        }

        public async Task<DeviceSession> RegisterDeviceAsync(string backendUrl, string mac, string secret, DeviceType deviceType, int? outletsCount)
        {
            var uri = ParseBackendUri(backendUrl);
            var request = new DeviceRegistrationRequest
            {
                DeviceId = mac,
                DeviceSecret = secret,
                DeviceType = deviceType,
                OutletsCount = outletsCount
            };

            LogAppended?.Invoke(this, $"REST: registering device {mac}");
            var result = await _backendApiClient.RegisterDeviceAsync(uri, request, _lifetimeCts.Token);

            _session = new DeviceSession
            {
                MacAddress = result.DeviceId,
                DeviceType = deviceType,
                SecretToken = result.SecretToken
            };

            LogAppended?.Invoke(this, $"REST: registered successfully ({result.DeviceId})");
            return _session;
        }

        public void SetExistingSession(DeviceSession session)
        {
            _session = session;
        }

        public async Task ConnectAndStartAsync(string host, int port, bool useTls, bool ignoreCert, bool autoPublishSensor, bool[] relayStates)
        {
            var session = RequireSession();
            var options = new MqttConnectionOptions(
                session.MacAddress,
                host,
                port,
                useTls,
                ignoreCert,
                session.SecretToken
            );

            await _mqttDeviceClient.ConnectAsync(options, _lifetimeCts.Token);
            await _mqttDeviceClient.PublishStatusAsync(session.MacAddress, true, _lifetimeCts.Token);

            if (session.DeviceType == DeviceType.PowerStrip)
            {
                await _mqttDeviceClient.SubscribeToCommandsAsync(session.MacAddress, _lifetimeCts.Token);
                await _mqttDeviceClient.PublishRelayStateAsync(session.MacAddress, relayStates, _lifetimeCts.Token);
                _heartbeatTimer.Start();
            }
            else if (session.DeviceType == DeviceType.Sensor && autoPublishSensor)
            {
                _sensorTimer.Start();
            }
        }

        public async Task DisconnectAsync(bool[]? currentRelays = null)
        {
            _sensorTimer.Stop();
            _heartbeatTimer.Stop();

            if (_session is not null && _mqttDeviceClient.IsConnected)
            {
                if (_session.DeviceType == DeviceType.PowerStrip && currentRelays is not null)
                {
                    await _mqttDeviceClient.PublishRelayStateAsync(_session.MacAddress, currentRelays, _lifetimeCts.Token);
                }
                await _mqttDeviceClient.PublishStatusAsync(_session.MacAddress, false, _lifetimeCts.Token);
            }

            await _mqttDeviceClient.DisconnectAsync(_lifetimeCts.Token);
        }

        public async Task PublishSensorManuallyAsync(double temp, double humidity)
        {
            var session = RequireSession(DeviceType.Sensor);
            var reading = new SensorReading { Temperature = temp, Humidity = humidity };
            await _mqttDeviceClient.PublishSensorReadingAsync(session.MacAddress, reading, _lifetimeCts.Token);
            LogAppended?.Invoke(this, $"MQTT → reading {reading.Temperature:0.0}°C / {reading.Humidity:0.0}%");
        }

        public async Task PublishRelaysManuallyAsync(bool[] relayStates)
        {
            var session = RequireSession(DeviceType.PowerStrip);
            await _mqttDeviceClient.PublishRelayStateAsync(session.MacAddress, relayStates, _lifetimeCts.Token);
        }

        public void ClearSession()
        {
            _session = null;
            LogAppended?.Invoke(this, "Device session cleared");
        }



        private async void SensorTimer_Tick(object? sender, EventArgs e)
        {
            if (_isPublishingReading || _session is null) return;

            _isPublishingReading = true;
            try
            {
                double temp = 21.5;
                double humidity = 50.0;

                if (GetSensorValuesDelegate is not null)
                {
                    var values = GetSensorValuesDelegate();
                    temp = values.Temperature;
                    humidity = values.Humidity;
                }

                var reading = new SensorReading { Temperature = temp, Humidity = humidity };
                await _mqttDeviceClient.PublishSensorReadingAsync(_session.MacAddress, reading, _lifetimeCts.Token);
                LogAppended?.Invoke(this, $"MQTT → auto reading {reading.Temperature:0.0}°C / {reading.Humidity:0.0}%");
            }
            catch (Exception ex)
            {
                LogAppended?.Invoke(this, $"MQTT: publish error — {ex.Message}");
            }
            finally
            {
                _isPublishingReading = false;
            }
        }

        private async void HeartbeatTimer_Tick(object? sender, EventArgs e)
        {
            try
            {
                if (_session?.DeviceType == DeviceType.PowerStrip && _mqttDeviceClient.IsConnected)
                {
                    if (GetCurrentRelayStatesDelegate is not null)
                    {
                        var states = GetCurrentRelayStatesDelegate();
                        await _mqttDeviceClient.PublishRelayStateAsync(_session.MacAddress, states, _lifetimeCts.Token);
                    }
                }
            }
            catch (Exception ex)
            {
                LogAppended?.Invoke(this, $"MQTT: heartbeat error — {ex.Message}");
            }
        }

        private DeviceSession RequireSession(DeviceType? expectedType = null)
        {
            if (_session is null)
                throw new InvalidOperationException("Device not registered");

            if (expectedType is not null && _session.DeviceType != expectedType)
                throw new InvalidOperationException("Device type mismatch");

            return _session;
        }

        private static Uri ParseBackendUri(string value)
        {
            if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri))
                throw new InvalidOperationException("Invalid backend URI");
            return uri;
        }

        public async ValueTask DisposeAsync()
        {
            _sensorTimer.Stop();
            _sensorTimer.Dispose();
            _heartbeatTimer.Stop();
            _heartbeatTimer.Dispose();
            _lifetimeCts.Cancel();
            _lifetimeCts.Dispose();
            await _mqttDeviceClient.DisposeAsync();
        }
    }
}