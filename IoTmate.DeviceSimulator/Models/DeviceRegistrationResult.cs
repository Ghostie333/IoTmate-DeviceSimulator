using System.Text.Json.Serialization;

namespace IoTmate.DeviceSimulator.Models
{
    public record DeviceRegistrationResult
    {
        [JsonPropertyName("deviceId")]
        public required string DeviceId { get; set; }
        [JsonPropertyName("secretToken")]
        public required string SecretToken { get; set; }
    }
}
