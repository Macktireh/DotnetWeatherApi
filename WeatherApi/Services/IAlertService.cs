using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Service for fetching weather alerts from the weather API.
/// </summary>
public interface IAlertService
{
    /// <summary>
    /// Fetches active weather alerts for a given location query (city name or lat,lon).
    /// </summary>
    Task<IEnumerable<WeatherAlert>> FetchAlertsAsync(string query);

    /// <summary>
    /// Gets a specific alert by its ID from the cache.
    /// </summary>
    WeatherAlert? GetAlertById(string alertId);

    /// <summary>
    /// Gets all currently active alerts.
    /// </summary>
    IEnumerable<WeatherAlert> GetActiveAlerts();
}
