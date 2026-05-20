using System.Collections.Concurrent;
using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// In-memory implementation of device registration and preferences storage.
/// In production, this would be backed by a database.
/// </summary>
public class DeviceRegistrationService : IDeviceRegistrationService
{
    private readonly ConcurrentDictionary<string, DeviceRegistration> _devices = new();
    private readonly ConcurrentDictionary<string, AlertPreferences> _preferences = new();
    private readonly ILogger<DeviceRegistrationService> _logger;

    public DeviceRegistrationService(ILogger<DeviceRegistrationService> logger)
    {
        _logger = logger;
    }

    public DeviceRegistration RegisterDevice(DeviceRegistration registration)
    {
        registration.RegisteredAt = DateTime.UtcNow;
        registration.LastUpdatedAt = DateTime.UtcNow;
        _devices[registration.DeviceId] = registration;

        _logger.LogInformation("Device registered: {DeviceId}, Platform: {Platform}",
            registration.DeviceId, registration.Platform);

        return registration;
    }

    public bool UnregisterDevice(string deviceId)
    {
        var removed = _devices.TryRemove(deviceId, out _);
        if (removed)
        {
            _preferences.TryRemove(deviceId, out _);
            _logger.LogInformation("Device unregistered: {DeviceId}", deviceId);
        }
        return removed;
    }

    public DeviceRegistration? GetDevice(string deviceId)
    {
        _devices.TryGetValue(deviceId, out var device);
        return device;
    }

    public AlertPreferences UpdatePreferences(AlertPreferences preferences)
    {
        preferences.LastUpdatedAt = DateTime.UtcNow;
        _preferences[preferences.DeviceId] = preferences;

        _logger.LogInformation("Preferences updated for device: {DeviceId}, AlertsEnabled: {Enabled}",
            preferences.DeviceId, preferences.AlertsEnabled);

        return preferences;
    }

    public AlertPreferences? GetPreferences(string deviceId)
    {
        _preferences.TryGetValue(deviceId, out var prefs);
        return prefs;
    }

    public IEnumerable<(DeviceRegistration Device, AlertPreferences Preferences)> GetOptedInDevices()
    {
        var optedIn = new List<(DeviceRegistration, AlertPreferences)>();

        foreach (var pref in _preferences.Values)
        {
            if (pref.AlertsEnabled && pref.NotificationPermissionGranted)
            {
                if (_devices.TryGetValue(pref.DeviceId, out var device))
                {
                    optedIn.Add((device, pref));
                }
            }
        }

        return optedIn;
    }
}
