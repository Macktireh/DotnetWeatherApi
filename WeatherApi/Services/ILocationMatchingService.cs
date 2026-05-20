using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Service for matching weather alerts to user locations.
/// </summary>
public interface ILocationMatchingService
{
    /// <summary>
    /// Determines if an alert is within the user's configured area using radius-based matching.
    /// </summary>
    bool IsAlertInUserArea(WeatherAlert alert, AlertPreferences preferences);

    /// <summary>
    /// Checks if the alert severity meets the user's minimum threshold.
    /// </summary>
    bool MeetsSeverityThreshold(WeatherAlert alert, string minimumSeverity);

    /// <summary>
    /// Calculates distance in km between two geographic points (Haversine formula).
    /// </summary>
    double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2);
}
