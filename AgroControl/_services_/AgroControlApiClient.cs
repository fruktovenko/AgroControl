using System.Net.Http.Json;
using AgroControl._models_;

namespace AgroControl._services_;

public sealed class AgroControlApiClient
{
    private readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(3)
    };

    public async Task<SensorData> GetStateAsync(string baseUrl, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            BuildUri(baseUrl, "/api/state"), cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<SensorData>(cancellationToken: cancellationToken)
               ?? throw new InvalidOperationException("Сервер вернул пустой ответ состояния.");
    }

    public Task SetPumpAsync(string baseUrl, bool isOn, CancellationToken cancellationToken = default) =>
        SendCommandAsync(baseUrl, $"/api/pump?on={(isOn ? 1 : 0)}", cancellationToken);

    public Task SetLampAsync(string baseUrl, bool isOn, int brightness, CancellationToken cancellationToken = default) =>
        SendCommandAsync(baseUrl,
            $"/api/lamp?on={(isOn ? 1 : 0)}&brightness={Math.Clamp(brightness, 0, 100)}",
            cancellationToken);

    public Task SetBrightnessAsync(string baseUrl, int brightness, CancellationToken cancellationToken = default) =>
        SendCommandAsync(baseUrl,
            $"/api/lamp/brightness?value={Math.Clamp(brightness, 0, 100)}",
            cancellationToken);

    private async Task SendCommandAsync(string baseUrl, string path, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsync(BuildUri(baseUrl, path), null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static string BuildUri(string baseUrl, string path)
    {
        var normalizedBase = baseUrl.Trim().TrimEnd('/');
        if (string.IsNullOrWhiteSpace(normalizedBase))
            throw new InvalidOperationException("Не указан адрес сервера.");

        return normalizedBase + path;
    }
}
