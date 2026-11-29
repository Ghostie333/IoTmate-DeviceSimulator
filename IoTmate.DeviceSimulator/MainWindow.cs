using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using IoTmate.DeviceSimulator.Models;
using IoTmate.DeviceSimulator.Services;

namespace IoTmate.DeviceSimulator
{
    public partial class MainWindow : Form
    {
        private bool _syncingTemperature;
        private bool _syncingHumidity;

        public MainWindow()
        {
            InitializeComponent();
            ShowSensorTab();
            UpdatePayloadPreview();
            InitializeSimulator();

            LoadSavedDevices();
        }

        private void LoadSavedDevices()
        {
            var json = Properties.Settings.Default.SavedDevicesJson;
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            try
            {
                var devices = JsonSerializer.Deserialize<List<SavedDevice>>(json) ?? [];
                var migrated = false;

                foreach (var device in devices)
                {
                    var protectedSecret = DeviceCredentialProtector.ProtectIfNeeded(device.DeviceSecret);
                    var protectedToken = DeviceCredentialProtector.ProtectIfNeeded(device.SecretToken);

                    if (protectedSecret != device.DeviceSecret)
                    {
                        device.DeviceSecret = protectedSecret;
                        migrated = true;
                    }

                    if (protectedToken != device.SecretToken)
                    {
                        device.SecretToken = protectedToken;
                        migrated = true;
                    }
                }

                if (migrated)
                {
                    try
                    {
                        Properties.Settings.Default.SavedDevicesJson = JsonSerializer.Serialize(devices);
                        Properties.Settings.Default.Save();
                    }
                    catch (Exception ex)
                    {
                        AppendLog($"Nie udało się zabezpieczyć zapisanych poświadczeń: {ex.Message}");
                    }
                }

                savedDevicesComboBox.SelectedIndexChanged -= SavedDevicesComboBox_SelectedIndexChanged;
                savedDevicesComboBox.DataSource = devices;
                savedDevicesComboBox.DisplayMember = nameof(SavedDevice.DeviceMacAddress);
                savedDevicesComboBox.SelectedIndex = -1;
                savedDevicesComboBox.SelectedIndexChanged += SavedDevicesComboBox_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                AppendLog($"Nie udało się wczytać zapisanych urządzeń: {ex.Message}");
            }
        }

        private void SavedDevicesComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (savedDevicesComboBox.SelectedItem is not SavedDevice selected)
            {
                return;
            }

            try
            {
                _simulator.ClearSession();
                var deviceSecret = DeviceCredentialProtector.UnprotectOrLegacy(selected.DeviceSecret);
                var secretToken = DeviceCredentialProtector.UnprotectOrLegacy(selected.SecretToken);
                macTextBox.Text = selected.DeviceMacAddress;
                deviceSecretTextBox.Text = deviceSecret;
                deviceTypeComboBox.SelectedIndex = selected.DeviceType == DeviceType.PowerStrip ? 1 : 0;

                if (!string.IsNullOrWhiteSpace(secretToken))
                {
                    _simulator.SetExistingSession(new DeviceSession
                    {
                        MacAddress = selected.DeviceMacAddress,
                        SecretToken = secretToken,
                        DeviceType = selected.DeviceType
                    });

                    tokenStatusLabel.Text = $"Backend: token {MaskSecret(secretToken)}";
                }
                else
                {
                    tokenStatusLabel.Text = "Backend: brak tokenu";
                }
            }
            catch (Exception ex)
            {
                tokenStatusLabel.Text = "Backend: nie można odczytać poświadczeń";
                AppendLog($"Nie udało się odszyfrować poświadczeń urządzenia: {ex.Message}");
            }
        }

        private void SaveDeviceToSettings(string mac, string deviceSecret, string secretToken, DeviceType type)
        {
            var devices = new List<SavedDevice>();
            var json = Properties.Settings.Default.SavedDevicesJson;

            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    devices = JsonSerializer.Deserialize<List<SavedDevice>>(json) ?? [];
                }
                catch (JsonException ex)
                {
                    AppendLog($"Nie udało się odczytać zapisanych urządzeń: {ex.Message}");
                    return;
                }
            }

            try
            {
                var protectedSecret = DeviceCredentialProtector.Protect(deviceSecret);
                var protectedToken = DeviceCredentialProtector.Protect(secretToken);
                var existing = devices.FirstOrDefault(device =>
                    string.Equals(device.DeviceMacAddress, mac, StringComparison.OrdinalIgnoreCase));

                if (existing is null)
                {
                    devices.Add(new SavedDevice
                    {
                        DeviceMacAddress = mac,
                        DeviceSecret = protectedSecret,
                        SecretToken = protectedToken,
                        DeviceType = type
                    });
                }
                else
                {
                    existing.DeviceSecret = protectedSecret;
                    existing.SecretToken = protectedToken;
                    existing.DeviceType = type;
                }

                Properties.Settings.Default.SavedDevicesJson = JsonSerializer.Serialize(devices);
                Properties.Settings.Default.Save();
                LoadSavedDevices();
            }
            catch (Exception ex)
            {
                AppendLog($"Nie udało się zapisać urządzenia lokalnie: {ex.Message}");
            }
        }

        private void SensorTabButton_Click(object? sender, EventArgs e)
        {
            ShowSensorTab();
        }

        private void StripTabButton_Click(object? sender, EventArgs e)
        {
            ShowStripTab();
        }

        private void ShowSensorTab()
        {
            sensorPanel.Visible = true;
            stripPanel.Visible = false;
            SetTabStyle(sensorTabButton, true);
            SetTabStyle(stripTabButton, false);
        }

        private void ShowStripTab()
        {
            sensorPanel.Visible = false;
            stripPanel.Visible = true;
            SetTabStyle(sensorTabButton, false);
            SetTabStyle(stripTabButton, true);
        }

        private static void SetTabStyle(Button button, bool active)
        {
            button.BackColor = active ? Color.FromArgb(37, 99, 235) : Color.FromArgb(30, 41, 59);
            button.ForeColor = active ? Color.White : Color.FromArgb(226, 232, 240);
            button.FlatAppearance.BorderSize = active ? 0 : 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
        }

        private void TemperatureTrackBar_ValueChanged(object? sender, EventArgs e)
        {
            if (_syncingTemperature)
            {
                return;
            }

            _syncingTemperature = true;
            temperatureNumeric.Value = temperatureTrackBar.Value;
            _syncingTemperature = false;

            UpdatePayloadPreview();
        }

        private void TemperatureNumeric_ValueChanged(object? sender, EventArgs e)
        {
            if (_syncingTemperature)
            {
                return;
            }

            _syncingTemperature = true;
            var rounded = Math.Clamp(
                (int)Math.Round(temperatureNumeric.Value, MidpointRounding.AwayFromZero),
                temperatureTrackBar.Minimum,
                temperatureTrackBar.Maximum);
            temperatureTrackBar.Value = rounded;
            _syncingTemperature = false;

            UpdatePayloadPreview();
        }

        private void HumidityTrackBar_ValueChanged(object? sender, EventArgs e)
        {
            if (_syncingHumidity)
            {
                return;
            }

            _syncingHumidity = true;
            humidityNumeric.Value = humidityTrackBar.Value;
            _syncingHumidity = false;

            UpdatePayloadPreview();
        }

        private void HumidityNumeric_ValueChanged(object? sender, EventArgs e)
        {
            if (_syncingHumidity)
            {
                return;
            }

            _syncingHumidity = true;
            var rounded = Math.Clamp(
                (int)Math.Round(humidityNumeric.Value, MidpointRounding.AwayFromZero),
                humidityTrackBar.Minimum,
                humidityTrackBar.Maximum);
            humidityTrackBar.Value = rounded;
            _syncingHumidity = false;

            UpdatePayloadPreview();
        }

        private void ClearLogButton_Click(object? sender, EventArgs e)
        {
            logRichTextBox.Clear();
        }

        private void UpdatePayloadPreview()
        {
            payloadPreviewLabel.Text = string.Create(
                CultureInfo.InvariantCulture,
                $"{{\"temperature\":{temperatureNumeric.Value:0.0},\"humidity\":{humidityNumeric.Value:0.0}}}");
        }
    }
}
