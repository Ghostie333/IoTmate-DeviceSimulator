namespace IoTmate.DeviceSimulator.Models
{
    public record DeviceSession
    {
        public required string MacAddress { get; set; }
        public required string SecretToken { get; set; }
        public DeviceType DeviceType { get; set; }
    }
}
