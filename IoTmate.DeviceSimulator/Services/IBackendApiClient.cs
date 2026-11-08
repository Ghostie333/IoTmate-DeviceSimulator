using IoTmate.DeviceSimulator.Models;

namespace IoTmate.DeviceSimulator.Services
{
    public interface IBackendApiClient
    {
        Task<DeviceRegistrationResult> RegisterDeviceAsync(
            Uri backendBaseUri,
            DeviceRegistrationRequest request,
            CancellationToken cancellationToken = default);
    }
}
