using IoTmate.DeviceSimulator.Models;

namespace IoTmate.DeviceSimulator.Services
{
    public interface IMqttDeviceClient : IAsyncDisposable
    {
        bool IsConnected { get; }

        event EventHandler<MqttConnectionStatusChangedEventArgs>? ConnectionStatusChanged;

        event EventHandler<RelayCommand>? CommandReceived;

        Task ConnectAsync(MqttConnectionOptions options, CancellationToken cancellationToken = default);

        Task DisconnectAsync(CancellationToken cancellationToken = default);

        Task PublishStatusAsync(string macAddress, bool online, CancellationToken cancellationToken = default);

        Task PublishSensorReadingAsync(string macAddress, SensorReading reading, CancellationToken cancellationToken = default);

        Task PublishRelayStateAsync(string macAddress, IReadOnlyList<bool> outletStates, CancellationToken cancellationToken = default);

        Task SubscribeToCommandsAsync(string macAddress, CancellationToken cancellationToken = default);
    }
}
