namespace IoTmate.DeviceSimulator.Models
{
    public record SavedDevice
    {
        public string DeviceMacAddress { get; set; } = string.Empty;
        public string DeviceSecret { get; set; } = string.Empty;
        public string SecretToken { get; set; } = string.Empty;
        public DeviceType DeviceType { get; set; }
    }
}