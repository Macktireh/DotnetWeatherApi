using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Manages device registrations and alert preferences.
/// </summary>
public interface IDeviceRegistrationService
{
    /// <summary>
    /// Registers a device for push notifications.
    /// </summary>
    DeviceRegistration RegisterDevice(DeviceRegistration registration);

    /// <summary>
    /// Removes a device registration.
    /// </summary>
    bool UnregisterDevice(string deviceId);

    /// <summary>
    /// Gets a device registration by device ID.
    /// </summary>
    DeviceRegistration? GetDevice(string deviceId);

    /// <summary>
    /// Updates alert preferences for a device.
    /// </summary>
    AlertPreferences UpdatePreferences(AlertPreferences preferences);

    /// <summary>
    /// Gets alert preferences for a device.
    /// </summary>
    AlertPreferences? GetPreferences(string deviceId);

    /// <summary>
    /// Gets all devices that have opted in for alerts.
    /// </summary>
    IEnumerable<(DeviceRegistration Device, AlertPreferences Preferences)> GetOptedInDevices();
}
