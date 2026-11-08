using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using IoTmate.DeviceSimulator.Models;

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
            try
            {
                string json = Properties.Settings.Default.SavedDevicesJson;
                if (string.IsNullOrWhiteSpace(json)) return;

                var devices = JsonSerializer.Deserialize<List<SavedDevice>>(json);
                if (devices is not null && devices.Count > 0)
                {
                    savedDevicesComboBox.SelectedIndexChanged -= SavedDevicesComboBox_SelectedIndexChanged;
                    savedDevicesComboBox.DataSource = devices;
                    savedDevicesComboBox.DisplayMember = "DeviceMacAddress";
                    savedDevicesComboBox.SelectedIndex = -1;
                    savedDevicesComboBox.SelectedIndexChanged += SavedDevicesComboBox_SelectedIndexChanged;
                }
            }
            catch (Exception)
            {
            }
        }

        private void SavedDevicesComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (savedDevicesComboBox.SelectedItem is SavedDevice selected)
            {
                macTextBox.Text = selected.DeviceMacAddress;
                deviceSecretTextBox.Text = selected.DeviceSecret;
                deviceTypeComboBox.SelectedIndex = selected.DeviceType == DeviceType.PowerStrip ? 1 : 0;

                if (!string.IsNullOrWhiteSpace(selected.SecretToken))
                {
                    _simulator.SetExistingSession(new DeviceSession
                    {
                        MacAddress = selected.DeviceMacAddress,
                        SecretToken = selected.SecretToken,
                        DeviceType = selected.DeviceType
                    });

                    tokenStatusLabel.Text = $"Backend: token {MaskSecret(selected.SecretToken)}";
                }
                else
                {
                    tokenStatusLabel.Text = "Backend: no token";
                }
            }
        }

        private void SaveDeviceToSettings(string mac, string secretToken, DeviceType type)
        {
            List<SavedDevice> devices = new();

            string json = Properties.Settings.Default.SavedDevicesJson;
            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    devices = JsonSerializer.Deserialize<List<SavedDevice>>(json) ?? new();
                }
                catch
                {
                }
            }

            string hardwareSecret = deviceSecretTextBox.Text.Trim();

            var existing = devices.FirstOrDefault(d => d.DeviceMacAddress.Equals(mac, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                existing.DeviceSecret = hardwareSecret;
                existing.SecretToken = secretToken;
                existing.DeviceType = type;
            }
            else
            {
                devices.Add(new SavedDevice
                {
                    DeviceMacAddress = mac,
                    DeviceSecret = hardwareSecret,
                    SecretToken = secretToken,
                    DeviceType = type
                });
            }

            Properties.Settings.Default.SavedDevicesJson = JsonSerializer.Serialize(devices);
            Properties.Settings.Default.Save();

            LoadSavedDevices();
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