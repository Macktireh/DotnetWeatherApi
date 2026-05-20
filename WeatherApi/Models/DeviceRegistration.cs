namespace WeatherApi.Models;

/// <summary>
/// Represents a device registered for push notifications.
/// </summary>
public class DeviceRegistration
{
    public string DeviceId { get; set; } = string.Empty;
    public string DeviceToken { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string Platform { get; set; } = string.Empty; // ios, android, web
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastUpdatedAt { get; set; }
}
