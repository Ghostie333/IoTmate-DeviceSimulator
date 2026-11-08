using System.Text.Json.Serialization;

namespace IoTmate.DeviceSimulator.Models
{
    public sealed record SensorReading
    {
        [JsonPropertyName("temperature")]
        public double Temperature {  get; set; }
        [JsonPropertyName("humidity")]
        public double Humidity { get; set; }
    }
}
