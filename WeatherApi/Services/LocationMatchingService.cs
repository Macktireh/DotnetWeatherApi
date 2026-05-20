using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Handles location matching logic for determining if an alert applies to a user's area.
/// Supports radius-based matching using the Haversine formula.
/// </summary>
public class LocationMatchingService : ILocationMatchingService
{
    private const double EarthRadiusKm = 6371.0;
    private readonly ILogger<LocationMatchingService> _logger;

    public LocationMatchingService(ILogger<LocationMatchingService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Determines if an alert matches any of the user's configured locations
    /// using radius-based matching.
    /// </summary>
    public bool IsAlertInUserArea(WeatherAlert alert, AlertPreferences preferences)
    {
        if (alert.Lat == null || alert.Lon == null)
        {
            // Fall back to area name matching if coordinates are not available
            return MatchByAreaName(alert, preferences);
        }

        foreach (var location in preferences.Locations)
        {
            double distance = CalculateDistanceKm(
                alert.Lat.Value, alert.Lon.Value,
                location.lat, location.lon);

            if (distance <= preferences.RadiusKm)
            {
                _logger.LogDebug(
                    "Alert {AlertId} matches location {Location} (distance: {Distance:F1} km, radius: {Radius} km)",
                    alert.AlertId, location.name, distance, preferences.RadiusKm);
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Checks if the alert severity meets or exceeds the user's minimum threshold.
    /// </summary>
    public bool MeetsSeverityThreshold(WeatherAlert alert, string minimumSeverity)
    {
        int alertLevel = GetSeverityLevel(alert.Severity);
        int thresholdLevel = GetSeverityLevel(minimumSeverity);
        return alertLevel >= thresholdLevel;
    }

    /// <summary>
    /// Calculates the distance between two geographic points using the Haversine formula.
    /// </summary>
    public double CalculateDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        double dLat = DegreesToRadians(lat2 - lat1);
        double dLon = DegreesToRadians(lon2 - lon1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusKm * c;
    }

    private bool MatchByAreaName(WeatherAlert alert, AlertPreferences preferences)
    {
        if (string.IsNullOrEmpty(alert.Areas))
            return false;

        var alertAreas = alert.Areas.ToLowerInvariant();

        foreach (var location in preferences.Locations)
        {
            if (alertAreas.Contains(location.name.ToLowerInvariant()))
            {
                _logger.LogDebug("Alert {AlertId} matches location {Location} by area name",
                    alert.AlertId, location.name);
                return true;
            }
        }

        return false;
    }

    private static int GetSeverityLevel(string severity)
    {
        return severity?.ToLowerInvariant() switch
        {
            "minor" => 1,
            "moderate" => 2,
            "severe" => 3,
            "extreme" => 4,
            _ => 0
        };
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}
