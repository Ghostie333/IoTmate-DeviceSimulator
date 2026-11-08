namespace IoTmate.DeviceSimulator.Models
{
    public class DeviceRegistrationRequest
    {
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceSecret { get; set; } = string.Empty;
        public DeviceType DeviceType { get; set; }
        public int? OutletsCount { get; set; }
    }
}