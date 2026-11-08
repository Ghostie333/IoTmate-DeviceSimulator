using IoTmate.DeviceSimulator.Models;
using System.Net.Http.Json;

namespace IoTmate.DeviceSimulator.Services
{
    public class BackendApiClient(HttpClient httpClient) : IBackendApiClient
    {
        public HttpClient HttpClient { get; } = httpClient;

        public async Task<DeviceRegistrationResult> RegisterDeviceAsync(Uri backendBaseUri, DeviceRegistrationRequest request, CancellationToken cancellationToken = default)
        {
            HttpResponseMessage response = await HttpClient.PostAsJsonAsync(backendBaseUri + "api/devices/register", request, cancellationToken: cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<DeviceRegistrationResult>(cancellationToken: cancellationToken);

            return result!;
        }
    }
}
