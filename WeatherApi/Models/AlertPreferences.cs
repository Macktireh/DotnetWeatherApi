namespace WeatherApi.Models;

/// <summary>
/// User/device alert preferences including opt-in status and location selections.
/// </summary>
public class AlertPreferences
{
    public string DeviceId { get; set; } = string.Empty;
    public bool AlertsEnabled { get; set; } = false;
    public bool NotificationPermissionGranted { get; set; } = false;
    public string MinimumSeverity { get; set; } = "Moderate"; // Moderate, Severe, Extreme
    public List<AlertLocation> Locations { get; set; } = new();
    public double RadiusKm { get; set; } = 50.0; // Default radius for location matching
    public DateTime? LastUpdatedAt { get; set; }
}

/// <summary>
/// Represents a location the user wants to monitor for alerts.
/// </summary>
public class AlertLocationPreference
{
    public string Name { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }
}
