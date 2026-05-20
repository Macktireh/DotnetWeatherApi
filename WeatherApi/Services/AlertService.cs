using System.Collections.Concurrent;
using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Fetches weather alerts from the weather API and caches them.
/// </summary>
public class AlertService : IAlertService
{
    private static readonly string? WEATHER_API_URL = Environment.GetEnvironmentVariable("WEATHER_API_URL");
    private static readonly string? WEATHER_API_KEY = Environment.GetEnvironmentVariable("WEATHER_API_KEY");
    private static readonly HttpClient _httpClient = new();
    private readonly ConcurrentDictionary<string, WeatherAlert> _alertCache = new();
    private readonly ILogger<AlertService> _logger;

    public AlertService(ILogger<AlertService> logger)
    {
        _logger = logger;
    }

    public async Task<IEnumerable<WeatherAlert>> FetchAlertsAsync(string query)
    {
        ValidateWeatherApiSettings();

        string apiUrl = $"{WEATHER_API_URL}/forecast.json?key={WEATHER_API_KEY}&q={query}&days=1&alerts=yes";

        try
        {
            var response = await _httpClient.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AlertsApiResponse>();

                if (result?.alerts?.alert == null || result.alerts.alert.Count == 0)
                {
                    return Enumerable.Empty<WeatherAlert>();
                }

                var alerts = result.alerts.alert.Select(a => new WeatherAlert
                {
                    AlertId = GenerateAlertId(a),
                    Headline = a.headline,
                    Description = a.desc,
                    Severity = a.severity,
                    EventType = a.@event,
                    Areas = a.areas,
                    Effective = DateTime.TryParse(a.effective, out var eff) ? eff : DateTime.UtcNow,
                    Expires = DateTime.TryParse(a.expires, out var exp) ? exp : DateTime.UtcNow.AddHours(24),
                    Lat = result.location?.lat,
                    Lon = result.location?.lon
                }).ToList();

                // Cache alerts
                foreach (var alert in alerts)
                {
                    _alertCache[alert.AlertId] = alert;
                }

                return alerts;
            }

            _logger.LogWarning("Weather API alerts request failed with status {StatusCode} for query {Query}",
                response.StatusCode, query);
            return Enumerable.Empty<WeatherAlert>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching alerts for query {Query}", query);
            return Enumerable.Empty<WeatherAlert>();
        }
    }

    public WeatherAlert? GetAlertById(string alertId)
    {
        _alertCache.TryGetValue(alertId, out var alert);
        return alert;
    }

    public IEnumerable<WeatherAlert> GetActiveAlerts()
    {
        var now = DateTime.UtcNow;
        return _alertCache.Values.Where(a => a.Expires > now).ToList();
    }

    private static string GenerateAlertId(AlertItem item)
    {
        // Create a deterministic ID based on alert content
        var input = $"{item.headline}_{item.@event}_{item.effective}_{item.areas}";
        using var sha = System.Security.Cryptography.SHA256.Create();
        var hash = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(hash)[..16].ToLower();
    }

    private static void ValidateWeatherApiSettings()
    {
        if (string.IsNullOrEmpty(WEATHER_API_URL) || string.IsNullOrEmpty(WEATHER_API_KEY))
        {
            throw new InvalidOperationException("WEATHER_API_URL and WEATHER_API_KEY must be set in the .env file.");
        }
    }
}
