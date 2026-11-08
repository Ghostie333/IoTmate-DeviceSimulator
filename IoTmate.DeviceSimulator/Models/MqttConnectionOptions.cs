namespace IoTmate.DeviceSimulator.Models
{
    public record MqttConnectionOptions(
        string MacAddress,
        string Host,
        int Port,
        bool UseTls,
        bool IgnoreCertificateErrors,
        string DeviceSecret);
}
