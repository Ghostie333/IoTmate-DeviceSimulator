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
            var characters = macAddress
                .Where(char.IsLetterOrDigit)
                .ToArray();

            return new string(characters).ToUpperInvariant();
        }
    }
}
