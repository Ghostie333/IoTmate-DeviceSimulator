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

            deviceTypeComboBox.SelectedIndex = 0;
            disconnectButton.Enabled = false;
        }

        private async void ConnectButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var host = mqttHostTextBox.Text.Trim();
                if (host.Length == 0) throw new InvalidOperationException("Provide MQTT host");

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
                AppendLog($"MQTT: connection error — {ex.Message}");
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
                AppendLog($"MQTT: disconnect error — {ex.Message}");
            }
        }

        private async void RegisterButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var mac = MqttTopics.NormalizeMac(macTextBox.Text);
                if (mac.Length != 12) throw new InvalidOperationException("MAC must be 12 characters");

                var secret = deviceSecretTextBox.Text.Trim();
                if (secret.Length == 0) throw new InvalidOperationException("Provide hardware secret");

                tokenStatusLabel.Text = "Backend: registering...";

                int? outletsCount = SelectedDeviceType == DeviceType.PowerStrip ? 4 : null;
                var session = await _simulator.RegisterDeviceAsync(
                    backendUrlTextBox.Text,
                    mac,
                    secret,
                    SelectedDeviceType,
                    outletsCount
                );

                tokenStatusLabel.Text = $"Backend: token {MaskSecret(session.SecretToken)}";
                SaveDeviceToSettings(session.MacAddress, session.SecretToken, session.DeviceType);

                if (session.DeviceType == DeviceType.PowerStrip) ShowStripTab();
                else ShowSensorTab();
            }
            catch (Exception ex)
            {
                tokenStatusLabel.Text = "Backend: registration error";
                AppendLog($"REST: error — {ex.Message}");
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
                AppendLog($"MQTT: disconnect error — {ex.Message}");
            }
            finally
            {
                _simulator.ClearSession();
                deviceSecretTextBox.Clear();
                tokenStatusLabel.Text = "Backend: no token";
                lastCommandLabel.Text = "Last command: ";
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
                AppendLog($"MQTT: publish error — {ex.Message}");
            }
        }

        private async void PublishStateButton_Click(object? sender, EventArgs e)
        {
            try
            {
                await _simulator.PublishRelaysManuallyAsync(CurrentRelayStates());
                AppendLog($"MQTT: state {FormatRelayStates()}");
            }
            catch (Exception ex)
            {
                AppendLog($"MQTT: publish error — {ex.Message}");
            }
        }

        private void Simulator_ConnectionStatusChanged(object? sender, bool isConnected)
        {
            RunOnUiThread(() =>
            {
                connectionStatusLabel.Text = isConnected ? "MQTT: connected" : "MQTT: disconnected";
                connectionStatusLabel.ForeColor = isConnected
                    ? Color.FromArgb(74, 222, 128)
                    : Color.FromArgb(248, 113, 113);

                connectButton.Enabled = !isConnected;
                disconnectButton.Enabled = isConnected;

                if (isConnected) AppendLog("MQTT: connected");
                else AppendLog("MQTT: disconnected");
            });
        }

        private void Simulator_CommandReceived(object? sender, RelayCommand command)
        {
            RunOnUiThread(() =>
            {
                var outlet = GetRelayCheckBox(command.OutletNumber);
                if (outlet is null)
                {
                    AppendLog($"MQTT: unknown outlet {command.OutletNumber}");
                    return;
                }

                outlet.Checked = command.IsOn;
                lastCommandLabel.Text = $"Last command: {command}";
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

        private void AutoPublishCheckBox_CheckedChanged(object? sender, EventArgs e) { }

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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _ = _simulator.DisposeAsync();
            base.OnFormClosed(e);
        }
    }
}