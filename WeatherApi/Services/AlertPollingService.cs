using WeatherApi.Models;

namespace WeatherApi.Services;

/// <summary>
/// Background service that periodically polls for weather alerts
/// and dispatches notifications to opted-in users within the SLA (≤ 2 minutes).
/// </summary>
public class AlertPollingService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AlertPollingService> _logger;
    private readonly TimeSpan _pollingInterval = TimeSpan.FromSeconds(60); // Poll every 60s to stay within 2-min SLA

    public AlertPollingService(IServiceProvider serviceProvider, ILogger<AlertPollingService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Alert polling service started. Polling interval: {Interval}s",
            _pollingInterval.TotalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PollAndNotifyAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during alert polling cycle");
            }

            await Task.Delay(_pollingInterval, stoppingToken);
        }

        _logger.LogInformation("Alert polling service stopped.");
    }

    private async Task PollAndNotifyAsync(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var deviceService = scope.ServiceProvider.GetRequiredService<IDeviceRegistrationService>();
        var alertService = scope.ServiceProvider.GetRequiredService<IAlertService>();
        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
        var locationService = scope.ServiceProvider.GetRequiredService<ILocationMatchingService>();

        var optedInDevices = deviceService.GetOptedInDevices().ToList();

        if (optedInDevices.Count == 0)
        {
            _logger.LogDebug("No opted-in devices found. Skipping alert poll.");
            return;
        }

        // Collect unique locations to query
        var locationsToQuery = optedInDevices
            .SelectMany(d => d.Preferences.Locations)
            .Select(l => $"{l.lat},{l.lon}")
            .Distinct()
            .ToList();

        _logger.LogDebug("Polling alerts for {Count} unique locations", locationsToQuery.Count);

        // Fetch alerts for each location
        var allAlerts = new List<WeatherAlert>();
        foreach (var locationQuery in locationsToQuery)
        {
            if (stoppingToken.IsCancellationRequested) break;

            var alerts = await alertService.FetchAlertsAsync(locationQuery);
            allAlerts.AddRange(alerts);
        }

        if (allAlerts.Count == 0)
        {
            _logger.LogDebug("No active alerts found.");
            return;
        }

        _logger.LogInformation("Found {AlertCount} alerts. Processing notifications for {DeviceCount} devices.",
            allAlerts.Count, optedInDevices.Count);

        // Match alerts to devices and send notifications
        foreach (var (device, preferences) in optedInDevices)
        {
            if (stoppingToken.IsCancellationRequested) break;

            foreach (var alert in allAlerts)
            {
                // Skip if already sent
                if (notificationService.HasAlertBeenSentToDevice(device.DeviceId, alert.AlertId))
                    continue;

                // Check severity threshold (AC3)
                if (!locationService.MeetsSeverityThreshold(alert, preferences.MinimumSeverity))
                    continue;

                // Check location match (AC6)
                if (!locationService.IsAlertInUserArea(alert, preferences))
                    continue;

                // Send notification (AC3 & AC4)
                await notificationService.SendAlertNotificationAsync(device, alert);
            }
        }
    }
}
