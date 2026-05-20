using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Service for sending push notifications to devices.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Sends a push notification for a weather alert to a specific device.
    /// </summary>
    Task<PushNotification> SendAlertNotificationAsync(DeviceRegistration device, WeatherAlert alert);

    /// <summary>
    /// Checks if a specific alert has already been sent to a device (deduplication).
    /// </summary>
    bool HasAlertBeenSentToDevice(string deviceId, string alertId);

    /// <summary>
    /// Gets notification history for a device.
    /// </summary>
    IEnumerable<PushNotification> GetNotificationHistory(string deviceToken, int limit = 50);
}
