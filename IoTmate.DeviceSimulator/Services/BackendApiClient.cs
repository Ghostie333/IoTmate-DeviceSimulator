using IoTmate.DeviceSimulator.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace IoTmate.DeviceSimulator.Services
{
    public sealed class BackendApiClient(HttpClient httpClient) : IBackendApiClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _httpClient = httpClient;

        public async Task<DeviceRegistrationResult> RegisterDeviceAsync(
            Uri backendBaseUri,
            DeviceRegistrationRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(backendBaseUri);
            ArgumentNullException.ThrowIfNull(request);

            var endpoint = new Uri(backendBaseUri, "/api/devices/register");
            using var response = await _httpClient.PostAsJsonAsync(
                endpoint,
                request,
                JsonOptions,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
                var detail = string.IsNullOrWhiteSpace(responseBody) ? response.ReasonPhrase : responseBody;
                throw new HttpRequestException(
                    $"Rejestracja urządzenia nie powiodła się (HTTP {(int)response.StatusCode}): {detail}",
                    null,
                    response.StatusCode);
            }

            var result = await response.Content.ReadFromJsonAsync<DeviceRegistrationResult>(
                JsonOptions,
                cancellationToken);

            return result ?? throw new InvalidOperationException("Backend zwrócił pustą odpowiedź rejestracji.");
        }
    }
}
