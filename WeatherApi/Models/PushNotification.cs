namespace WeatherApi.Models;

/// <summary>
/// Represents a push notification to be sent to a device.
/// </summary>
public class PushNotification
{
    public string NotificationId { get; set; } = Guid.NewGuid().ToString();
    public string DeviceToken { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public NotificationMetadata Metadata { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentAt { get; set; }
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
}

/// <summary>
/// Deep link payload metadata included in the notification.
/// </summary>
public class NotificationMetadata
{
    public string AlertId { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
}

public enum NotificationStatus
{
    Pending,
    Sent,
    Failed,
    Delivered
}
