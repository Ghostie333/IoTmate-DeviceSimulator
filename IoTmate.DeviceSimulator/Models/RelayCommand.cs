namespace IoTmate.DeviceSimulator.Models
{
    public sealed record RelayCommand(int OutletNumber, bool IsOn)
    {
        public override string ToString()
        {
            return $"{(IsOn ? "ON" : "OFF")}_{OutletNumber}";
        }

        public static bool TryParse(string payload, out RelayCommand? command)
        {
            command = null;
            if (string.IsNullOrWhiteSpace(payload))
            {
                return false;
            }

            var parts = payload.Trim().Split(
                '_',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length != 2 || !int.TryParse(parts[1], out var outlet))
            {
                return false;
            }

            if (outlet is < 1 or > 4)
            {
                return false;
            }

            bool isOn;
            if (parts[0].Equals("ON", StringComparison.OrdinalIgnoreCase))
            {
                isOn = true;
            }
            else if (parts[0].Equals("OFF", StringComparison.OrdinalIgnoreCase))
            {
                isOn = false;
            }
            else
            {
                return false;
            }

            command = new RelayCommand(outlet, isOn);
            return true;
        }
    }
}
