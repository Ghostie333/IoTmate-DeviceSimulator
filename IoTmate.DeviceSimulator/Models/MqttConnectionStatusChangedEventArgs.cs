namespace IoTmate.DeviceSimulator.Models
{
    public record MqttConnectionStatusChangedEventArgs(bool IsConnected, string? Reason = null);
}
