namespace IoTmate.DeviceSimulator.Models
{
    public static class MqttTopics
    {
        public const string OnlinePayload = "{\"online\":true}";
        public const string OfflinePayload = "{\"online\":false}";

        public static string Status(string macAddress) => $"devices/{NormalizeMac(macAddress)}/status";

        public static string State(string macAddress) => $"devices/{NormalizeMac(macAddress)}/state";

        public static string Command(string macAddress) => $"devices/{NormalizeMac(macAddress)}/command";

        public static string NormalizeMac(string macAddress)
        {
            if (string.IsNullOrWhiteSpace(macAddress))
            {
                return string.Empty;
            }

            var normalized = new string(macAddress
                .Where(character => character is not ':' and not '-' and not '.' and not ' ')
                .ToArray());

            if (normalized.Length != 12 || normalized.Any(character => !Uri.IsHexDigit(character)))
            {
                return string.Empty;
            }

            return normalized.ToUpperInvariant();
        }
    }
}
