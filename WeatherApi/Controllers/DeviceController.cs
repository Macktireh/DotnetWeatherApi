using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

/// <summary>
/// Controller for device registration and alert preferences management.
/// Handles AC1 (opt-in) and AC2 (device registration).
/// </summary>
[ApiController]
[Route("api/devices")]
public class DeviceController : ControllerBase
{
    private readonly IDeviceRegistrationService _deviceService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<DeviceController> _logger;

    public DeviceController(
        IDeviceRegistrationService deviceService,
        INotificationService notificationService,
        ILogger<DeviceController> logger)
    {
        _deviceService = deviceService;
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <summary>
    /// Registers a device for push notifications (AC2).
    /// </summary>
    [HttpPost("register")]
    public ActionResult<DeviceRegistration> RegisterDevice([FromBody] DeviceRegistrationRequest request)
    {
        if (string.IsNullOrEmpty(request.DeviceId) || string.IsNullOrEmpty(request.DeviceToken))
        {
            return BadRequest(new { error = "DeviceId and DeviceToken are required." });
        }

        if (string.IsNullOrEmpty(request.Platform) ||
            !new[] { "ios", "android", "web" }.Contains(request.Platform.ToLower()))
        {
            return BadRequest(new { error = "Platform must be 'ios', 'android', or 'web'." });
        }

        var registration = new DeviceRegistration
        {
            DeviceId = request.DeviceId,
            DeviceToken = request.DeviceToken,
            UserId = request.UserId,
            Platform = request.Platform.ToLower()
        };

        var result = _deviceService.RegisterDevice(registration);
        return Ok(result);
    }

    /// <summary>
    /// Unregisters a device from push notifications.
    /// </summary>
    [HttpDelete("{deviceId}")]
    public ActionResult UnregisterDevice(string deviceId)
    {
        var removed = _deviceService.UnregisterDevice(deviceId);

        if (!removed)
        {
            return NotFound(new { error = $"Device '{deviceId}' not found." });
        }

        return Ok(new { message = "Device unregistered successfully." });
    }

    /// <summary>
    /// Updates alert preferences for a device (AC1 - opt-in/opt-out).
    /// </summary>
    [HttpPut("{deviceId}/preferences")]
    public ActionResult<AlertPreferences> UpdatePreferences(
        string deviceId,
        [FromBody] AlertPreferencesRequest request)
    {
        var device = _deviceService.GetDevice(deviceId);
        if (device == null)
        {
            return NotFound(new { error = $"Device '{deviceId}' not found. Register the device first." });
        }

        var preferences = new AlertPreferences
        {
            DeviceId = deviceId,
            AlertsEnabled = request.AlertsEnabled,
            NotificationPermissionGranted = request.NotificationPermissionGranted,
            MinimumSeverity = request.MinimumSeverity ?? "Moderate",
            Locations = request.Locations?.Select(l => new AlertLocation
            {
                name = l.Name,
                lat = l.Lat,
                lon = l.Lon
            }).ToList() ?? new List<AlertLocation>(),
            RadiusKm = request.RadiusKm ?? 50.0
        };

        var result = _deviceService.UpdatePreferences(preferences);
        return Ok(result);
    }

    /// <summary>
    /// Gets current alert preferences for a device.
    /// </summary>
    [HttpGet("{deviceId}/preferences")]
    public ActionResult<AlertPreferences> GetPreferences(string deviceId)
    {
        var device = _deviceService.GetDevice(deviceId);
        if (device == null)
        {
            return NotFound(new { error = $"Device '{deviceId}' not found." });
        }

        var preferences = _deviceService.GetPreferences(deviceId);
        if (preferences == null)
        {
            return Ok(new AlertPreferences { DeviceId = deviceId });
        }

        return Ok(preferences);
    }

    /// <summary>
    /// Gets notification history for a device.
    /// </summary>
    [HttpGet("{deviceId}/notifications")]
    public ActionResult<IEnumerable<PushNotification>> GetNotificationHistory(
        string deviceId,
        [FromQuery] int limit = 50)
    {
        var device = _deviceService.GetDevice(deviceId);
        if (device == null)
        {
            return NotFound(new { error = $"Device '{deviceId}' not found." });
        }

        var notifications = _notificationService.GetNotificationHistory(device.DeviceToken, limit);
        return Ok(notifications);
    }
}

/// <summary>
/// Request model for device registration.
/// </summary>
public class DeviceRegistrationRequest
{
    public string DeviceId { get; set; } = string.Empty;
    public string DeviceToken { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string Platform { get; set; } = string.Empty;
}

/// <summary>
/// Request model for updating alert preferences.
/// </summary>
public class AlertPreferencesRequest
{
    public bool AlertsEnabled { get; set; }
    public bool NotificationPermissionGranted { get; set; }
    public string? MinimumSeverity { get; set; }
    public List<LocationRequest>? Locations { get; set; }
    public double? RadiusKm { get; set; }
}

/// <summary>
/// Location in a preferences request.
/// </summary>
public class LocationRequest
{
    public string Name { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }
}
