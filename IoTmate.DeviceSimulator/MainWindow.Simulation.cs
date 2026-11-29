using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using IoTmate.DeviceSimulator.Core;
using IoTmate.DeviceSimulator.Models;

namespace IoTmate.DeviceSimulator
{
    public partial class MainWindow
    {
        private readonly SimulatorEngine _simulator = new();

        private DeviceType SelectedDeviceType =>
            deviceTypeComboBox.SelectedIndex == 1 ? DeviceType.PowerStrip : DeviceType.Sensor;

        private void InitializeSimulator()
        {
            _simulator.ConnectionStatusChanged += Simulator_ConnectionStatusChanged;
            _simulator.CommandReceived += Simulator_CommandReceived;
            _simulator.LogAppended += (s, msg) => AppendLog(msg);
            _simulator.GetCurrentRelayStatesDelegate = CurrentRelayStates;
            _simulator.GetSensorValuesDelegate = () => ((double)temperatureNumeric.Value, (double)humidityNumeric.Value);

            _simulator.ConfigureTimers((int)intervalNumeric.Value, (int)heartbeatNumeric.Value);
            _simulator.SetAutoSensorPublishing(autoPublishCheckBox.Checked);

            deviceTypeComboBox.SelectedIndex = 0;
            disconnectButton.Enabled = false;
            ignoreCertCheckBox.Enabled = tlsCheckBox.Checked;
        }

        private async void ConnectButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var host = mqttHostTextBox.Text.Trim();
                if (host.Length == 0) throw new InvalidOperationException("Podaj adres brokera MQTT.");

                await _simulator.ConnectAndStartAsync(
                    host,
                    (int)mqttPortNumeric.Value,
                    tlsCheckBox.Checked,
                    ignoreCertCheckBox.Checked,
                    autoPublishCheckBox.Checked,
                    CurrentRelayStates()
                );
            }
            catch (Exception ex)
            {
                AppendLog($"MQTT: błąd połączenia — {ex.Message}");
            }
        }

        private async void DisconnectButton_Click(object? sender, EventArgs e)
        {
            try
            {
                await _simulator.DisconnectAsync(CurrentRelayStates());
            }
            catch (Exception ex)
            {
                AppendLog($"MQTT: błąd rozłączania — {ex.Message}");
            }
        }

        private async void RegisterButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var mac = MqttTopics.NormalizeMac(macTextBox.Text);
                if (mac.Length != 12) throw new InvalidOperationException("MAC musi zawierać 12 cyfr szesnastkowych.");

                var secret = deviceSecretTextBox.Text.Trim();
                if (secret.Length == 0) throw new InvalidOperationException("Podaj sekret sprzętowy.");

                tokenStatusLabel.Text = "Backend: rejestracja...";

                int? outletsCount = SelectedDeviceType == DeviceType.PowerStrip ? 4 : null;
                var session = await _simulator.RegisterDeviceAsync(
                    backendUrlTextBox.Text,
                    mac,
                    secret,
                    SelectedDeviceType,
                    outletsCount
                );

                tokenStatusLabel.Text = $"Backend: token {MaskSecret(session.SecretToken)}";
                SaveDeviceToSettings(session.MacAddress, secret, session.SecretToken, session.DeviceType);

                if (session.DeviceType == DeviceType.PowerStrip) ShowStripTab();
                else ShowSensorTab();
            }
            catch (Exception ex)
            {
                tokenStatusLabel.Text = "Backend: błąd rejestracji";
                AppendLog($"REST: błąd — {ex.Message}");
            }
        }

        private async void ClearDeviceButton_Click(object? sender, EventArgs e)
        {
            try
            {
                await _simulator.DisconnectAsync();
            }
            catch (Exception ex)
            {
                AppendLog($"MQTT: błąd rozłączania — {ex.Message}");
            }
            finally
            {
                _simulator.ClearSession();
                savedDevicesComboBox.SelectedIndex = -1;
                macTextBox.Clear();
                deviceSecretTextBox.Clear();
                deviceTypeComboBox.SelectedIndex = 0;
                tokenStatusLabel.Text = "Backend: brak tokenu";
                lastCommandLabel.Text = "Ostatnia komenda: —";
                ShowSensorTab();
                AppendLog("Dane urządzenia wyczyszczone.");
            }
        }

        private async void PublishReadingButton_Click(object? sender, EventArgs e)
        {
            try
            {
                await _simulator.PublishSensorManuallyAsync((double)temperatureNumeric.Value, (double)humidityNumeric.Value);
            }
            catch (Exception ex)
            {
                AppendLog($"MQTT: błąd publikacji — {ex.Message}");
            }
        }

        private async void PublishStateButton_Click(object? sender, EventArgs e)
        {
            try
            {
                await _simulator.PublishRelaysManuallyAsync(CurrentRelayStates());
                AppendLog($"MQTT: stan {FormatRelayStates()}");
            }
            catch (Exception ex)
            {
                AppendLog($"MQTT: błąd publikacji — {ex.Message}");
            }
        }

        private void Simulator_ConnectionStatusChanged(object? sender, bool isConnected)
        {
            RunOnUiThread(() =>
            {
                connectionStatusLabel.Text = isConnected ? "MQTT: połączono" : "MQTT: rozłączono";
                connectionStatusLabel.ForeColor = isConnected
                    ? Color.FromArgb(74, 222, 128)
                    : Color.FromArgb(248, 113, 113);

                connectButton.Enabled = !isConnected;
                disconnectButton.Enabled = isConnected;
                savedDevicesComboBox.Enabled = !isConnected;
                macTextBox.Enabled = !isConnected;
                deviceSecretTextBox.Enabled = !isConnected;
                deviceTypeComboBox.Enabled = !isConnected;
                registerButton.Enabled = !isConnected;

                if (isConnected) AppendLog("MQTT: połączono");
                else AppendLog("MQTT: rozłączono");
            });
        }

        private void Simulator_CommandReceived(object? sender, RelayCommand command)
        {
            RunOnUiThread(() =>
            {
                var outlet = GetRelayCheckBox(command.OutletNumber);
                if (outlet is null)
                {
                    AppendLog($"MQTT: nieznane gniazdo {command.OutletNumber}");
                    return;
                }

                outlet.Checked = command.IsOn;
                lastCommandLabel.Text = $"Ostatnia komenda: {command}";
                AppendLog($"MQTT ← {command}");
            });
        }

        private void IntervalNumeric_ValueChanged(object? sender, EventArgs e)
        {
            _simulator.ConfigureTimers((int)intervalNumeric.Value, (int)heartbeatNumeric.Value);
        }

        private void HeartbeatNumeric_ValueChanged(object? sender, EventArgs e)
        {
            _simulator.ConfigureTimers((int)intervalNumeric.Value, (int)heartbeatNumeric.Value);
        }

        private void DeviceTypeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (SelectedDeviceType == DeviceType.PowerStrip) ShowStripTab();
            else ShowSensorTab();
        }

        private void AutoPublishCheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            _simulator.SetAutoSensorPublishing(autoPublishCheckBox.Checked);
        }

        private void TlsCheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            ignoreCertCheckBox.Enabled = tlsCheckBox.Checked;
            if (!tlsCheckBox.Checked)
            {
                ignoreCertCheckBox.Checked = false;
            }
        }

        private bool[] CurrentRelayStates() =>
        [
            relay1CheckBox.Checked,
            relay2CheckBox.Checked,
            relay3CheckBox.Checked,
            relay4CheckBox.Checked
        ];

        private string FormatRelayStates() =>
            string.Join(",", CurrentRelayStates().Select(state => state ? "ON" : "OFF"));

        private CheckBox? GetRelayCheckBox(int outletNumber) => outletNumber switch
        {
            1 => relay1CheckBox,
            2 => relay2CheckBox,
            3 => relay3CheckBox,
            4 => relay4CheckBox,
            _ => null
        };

        private static string MaskSecret(string secret) =>
            secret.Length <= 8 ? "****" : $"{secret[..4]}...{secret[^4..]}";

        private void AppendLog(string message)
        {
            RunOnUiThread(() => logRichTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}"));
        }

        private void RunOnUiThread(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        private bool _shutdownStarted;
        private bool _shutdownCompleted;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_shutdownCompleted)
            {
                base.OnFormClosing(e);
                return;
            }

            e.Cancel = true;
            base.OnFormClosing(e);

            if (!_shutdownStarted)
            {
                _shutdownStarted = true;
                _ = CloseAfterShutdownAsync();
            }
        }

        private async Task CloseAfterShutdownAsync()
        {
            try
            {
                await _simulator.DisposeAsync();
            }
            catch (Exception ex)
            {
                AppendLog($"Błąd zamykania symulatora: {ex.Message}");
            }
            finally
            {
                _shutdownCompleted = true;
                if (!IsDisposed)
                {
                    BeginInvoke(new Action(Close));
                }
            }
        }
    }
}