using IoTmate.DeviceSimulator.Models;
using IoTmate.DeviceSimulator.Services;

namespace IoTmate.DeviceSimulator.Core
{
    public sealed class SimulatorEngine : IAsyncDisposable
    {
        private static readonly HttpClient HttpClient = new();
        private readonly BackendApiClient _backendApiClient = new(HttpClient);
        private readonly MqttDeviceClient _mqttDeviceClient = new();
        private readonly CancellationTokenSource _lifetimeCts = new();
        private readonly System.Windows.Forms.Timer _sensorTimer = new();
        private readonly System.Windows.Forms.Timer _heartbeatTimer = new();

        private DeviceSession? _session;
        private bool _isPublishingReading;
        private bool _autoPublishSensorEnabled;

        public event EventHandler<bool>? ConnectionStatusChanged;
        public event EventHandler<RelayCommand>? CommandReceived;
        public event EventHandler<string>? LogAppended;

        public bool IsConnected => _mqttDeviceClient.IsConnected;
        public DeviceSession? CurrentSession => _session;
        public Func<bool[]>? GetCurrentRelayStatesDelegate { get; set; }
        public Func<(double Temperature, double Humidity)>? GetSensorValuesDelegate { get; set; }

        public SimulatorEngine()
        {
            _mqttDeviceClient.ConnectionStatusChanged += MqttDeviceClient_ConnectionStatusChanged;
            _mqttDeviceClient.CommandReceived += (_, command) => CommandReceived?.Invoke(this, command);

            _sensorTimer.Tick += SensorTimer_Tick;
            _heartbeatTimer.Tick += HeartbeatTimer_Tick;
        }

        public void ConfigureTimers(int sensorIntervalMs, int heartbeatIntervalMs)
        {
            _sensorTimer.Interval = sensorIntervalMs > 0 ? sensorIntervalMs : 2000;
            _heartbeatTimer.Interval = heartbeatIntervalMs > 0 ? heartbeatIntervalMs : 2000;
        }

        public void SetAutoSensorPublishing(bool enabled)
        {
            _autoPublishSensorEnabled = enabled;
            UpdateTimers();
        }

        public async Task<DeviceSession> RegisterDeviceAsync(
            string backendUrl,
            string mac,
            string secret,
            DeviceType deviceType,
            int? outletsCount)
        {
            var uri = ParseBackendUri(backendUrl);
            var normalizedMac = MqttTopics.NormalizeMac(mac);
            if (normalizedMac.Length == 0)
            {
                throw new ArgumentException("MAC musi zawierać 12 cyfr szesnastkowych.", nameof(mac));
            }

            if (string.IsNullOrWhiteSpace(secret))
            {
                throw new ArgumentException("Sekret sprzętowy jest wymagany.", nameof(secret));
            }

            var request = new DeviceRegistrationRequest
            {
                DeviceId = normalizedMac,
                DeviceSecret = secret.Trim(),
                DeviceType = deviceType,
                OutletsCount = deviceType == DeviceType.PowerStrip ? outletsCount ?? 4 : null
            };

            LogAppended?.Invoke(this, $"REST: rejestracja urządzenia {normalizedMac}");
            var result = await _backendApiClient.RegisterDeviceAsync(uri, request, _lifetimeCts.Token);

            _session = new DeviceSession
            {
                MacAddress = MqttTopics.NormalizeMac(result.DeviceId),
                DeviceType = deviceType,
                SecretToken = result.SecretToken
            };

            if (_session.MacAddress.Length == 0)
            {
                throw new InvalidOperationException("Backend zwrócił nieprawidłowy identyfikator urządzenia.");
            }

            UpdateTimers();
            LogAppended?.Invoke(this, $"REST: urządzenie {_session.MacAddress} zostało zarejestrowane");
            return _session;
        }

        public void SetExistingSession(DeviceSession session)
        {
            ArgumentNullException.ThrowIfNull(session);
            _session = session;
            UpdateTimers();
        }

        public async Task ConnectAndStartAsync(
            string host,
            int port,
            bool useTls,
            bool ignoreCert,
            bool autoPublishSensor,
            bool[] relayStates)
        {
            var session = RequireSession();
            _autoPublishSensorEnabled = autoPublishSensor;

            var options = new MqttConnectionOptions(
                session.MacAddress,
                host,
                port,
                useTls,
                ignoreCert,
                session.SecretToken);

            await _mqttDeviceClient.ConnectAsync(options, _lifetimeCts.Token);
            await _mqttDeviceClient.PublishStatusAsync(session.MacAddress, true, _lifetimeCts.Token);

            if (session.DeviceType == DeviceType.PowerStrip)
            {
                await _mqttDeviceClient.SubscribeToCommandsAsync(session.MacAddress, _lifetimeCts.Token);
                await _mqttDeviceClient.PublishRelayStateAsync(session.MacAddress, relayStates, _lifetimeCts.Token);
            }

            UpdateTimers();
        }

        public async Task DisconnectAsync(bool[]? currentRelays = null)
        {
            _sensorTimer.Stop();
            _heartbeatTimer.Stop();

            if (_session?.DeviceType == DeviceType.PowerStrip && currentRelays is not null && IsConnected)
            {
                await _mqttDeviceClient.PublishRelayStateAsync(_session.MacAddress, currentRelays, _lifetimeCts.Token);
            }

            await _mqttDeviceClient.DisconnectAsync(_lifetimeCts.Token);
        }

        public async Task PublishSensorManuallyAsync(double temperature, double humidity)
        {
            var session = RequireSession(DeviceType.Sensor);
            var reading = new SensorReading
            {
                Temperature = temperature,
                Humidity = humidity
            };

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
            _sensorTimer.Stop();
            _heartbeatTimer.Stop();
            _session = null;
        }

        private void MqttDeviceClient_ConnectionStatusChanged(
            object? sender,
            MqttConnectionStatusChangedEventArgs args)
        {
            if (!args.IsConnected)
            {
                _sensorTimer.Stop();
                _heartbeatTimer.Stop();
            }

            ConnectionStatusChanged?.Invoke(this, args.IsConnected);
        }

        private async void SensorTimer_Tick(object? sender, EventArgs e)
        {
            if (_isPublishingReading || _session?.DeviceType != DeviceType.Sensor || !IsConnected)
            {
                return;
            }

            _isPublishingReading = true;
            try
            {
                var values = GetSensorValuesDelegate?.Invoke() ?? (21.5, 50.0);
                var reading = new SensorReading
                {
                    Temperature = values.Temperature,
                    Humidity = values.Humidity
                };

                await _mqttDeviceClient.PublishSensorReadingAsync(
                    _session.MacAddress,
                    reading,
                    _lifetimeCts.Token);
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
            if (_session?.DeviceType != DeviceType.PowerStrip || !IsConnected)
            {
                return;
            }

            try
            {
                var relayStates = GetCurrentRelayStatesDelegate?.Invoke();
                if (relayStates is not null)
                {
                    await _mqttDeviceClient.PublishRelayStateAsync(
                        _session.MacAddress,
                        relayStates,
                        _lifetimeCts.Token);
                }
            }
            catch (Exception ex)
            {
                LogAppended?.Invoke(this, $"MQTT: heartbeat error — {ex.Message}");
            }
        }

        private void UpdateTimers()
        {
            var canPublish = IsConnected && _session is not null;
            if (canPublish && _session!.DeviceType == DeviceType.Sensor && _autoPublishSensorEnabled)
            {
                _sensorTimer.Start();
            }
            else
            {
                _sensorTimer.Stop();
            }

            if (canPublish && _session!.DeviceType == DeviceType.PowerStrip)
            {
                _heartbeatTimer.Start();
            }
            else
            {
                _heartbeatTimer.Stop();
            }
        }

        private DeviceSession RequireSession(DeviceType? expectedType = null)
        {
            if (_session is null)
            {
                throw new InvalidOperationException("Najpierw zarejestruj urządzenie.");
            }

            if (expectedType is not null && _session.DeviceType != expectedType)
            {
                throw new InvalidOperationException("Typ urządzenia nie pasuje do wybranej operacji.");
            }

            return _session;
        }

        private static Uri ParseBackendUri(string value)
        {
            if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidOperationException("Nieprawidłowy adres backendu.");
            }

            return uri;
        }

        public async ValueTask DisposeAsync()
        {
            _sensorTimer.Stop();
            _heartbeatTimer.Stop();
            _sensorTimer.Dispose();
            _heartbeatTimer.Dispose();

            if (!_lifetimeCts.IsCancellationRequested)
            {
                _lifetimeCts.Cancel();
            }

            await _mqttDeviceClient.DisposeAsync();
            _lifetimeCts.Dispose();
        }
    }
}
