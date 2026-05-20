using System.Collections.Concurrent;
using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Handles building and dispatching push notifications.
/// In production, this would integrate with FCM, APNs, or a push notification service.
/// Currently logs notifications and stores them for retrieval via API.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly ConcurrentBag<PushNotification> _sentNotifications = new();
    private readonly ConcurrentDictionary<string, HashSet<string>> _sentAlertsByDevice = new();
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public async Task<PushNotification> SendAlertNotificationAsync(
        DeviceRegistration device,
        WeatherAlert alert)
    {
        var notification = new PushNotification
        {
            DeviceToken = device.DeviceToken,
            Title = BuildTitle(alert),
            Body = BuildBody(alert),
            Metadata = new NotificationMetadata
            {
                AlertId = alert.AlertId,
                Location = alert.Areas,
                Severity = alert.Severity,
                EventType = alert.EventType
            }
        };

        // Simulate async push delivery
        await Task.Delay(10);

        notification.SentAt = DateTime.UtcNow;
        notification.Status = NotificationStatus.Sent;
        _sentNotifications.Add(notification);

        // Track which alerts have been sent to which devices to avoid duplicates
        var deviceAlerts = _sentAlertsByDevice.GetOrAdd(device.DeviceId, _ => new HashSet<string>());
        lock (deviceAlerts)
        {
            deviceAlerts.Add(alert.AlertId);
        }

        _logger.LogInformation(
            "Notification sent to device {DeviceId}: [{Severity}] {Title}",
            device.DeviceId, alert.Severity, notification.Title);

        return notification;
    }

    public bool HasAlertBeenSentToDevice(string deviceId, string alertId)
    {
        if (_sentAlertsByDevice.TryGetValue(deviceId, out var alerts))
        {
            lock (alerts)
            {
                return alerts.Contains(alertId);
            }
        }
        return false;
    }

    public IEnumerable<PushNotification> GetNotificationHistory(string deviceToken, int limit = 50)
    {
        return _sentNotifications
            .Where(n => n.DeviceToken == deviceToken)
            .OrderByDescending(n => n.CreatedAt)
            .Take(limit)
            .ToList();
    }

    private static string BuildTitle(WeatherAlert alert)
    {
        // AC4: Title should be a concise alert headline
        if (!string.IsNullOrEmpty(alert.Headline) && alert.Headline.Length <= 80)
        {
            return alert.Headline;
        }

        return $"{alert.Severity} {alert.EventType} Warning";
    }

    private static string BuildBody(WeatherAlert alert)
    {
        // AC4: Body should be a short description
        if (!string.IsNullOrEmpty(alert.Description))
        {
            return alert.Description.Length > 150
                ? alert.Description[..147] + "..."
                : alert.Description;
        }

        return $"{alert.EventType} expected in your area. Stay safe.";
    }
}
