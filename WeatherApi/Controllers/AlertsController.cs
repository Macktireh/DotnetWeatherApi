using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

/// <summary>
/// Controller for weather alerts - fetching alerts and viewing alert details.
/// </summary>
[ApiController]
[Route("api/alerts")]
public class AlertsController : ControllerBase
{
    private readonly IAlertService _alertService;
    private readonly ILogger<AlertsController> _logger;

    public AlertsController(IAlertService alertService, ILogger<AlertsController> logger)
    {
        _alertService = alertService;
        _logger = logger;
    }

    /// <summary>
    /// Fetches current weather alerts for a given location.
    /// </summary>
    /// <param name="q">Location query (city name, lat/lon, postal code)</param>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WeatherAlert>>> GetAlerts([FromQuery] string? q)
    {
        if (string.IsNullOrEmpty(q))
        {
            return BadRequest(new { error = "Query parameter 'q' is required (city name, lat/lon, or postal code)." });
        }

        var alerts = await _alertService.FetchAlertsAsync(q);
        return Ok(alerts);
    }

    /// <summary>
    /// Gets a specific alert by ID (AC5 - deep link target for alert details).
    /// </summary>
    /// <param name="alertId">The alert ID from the notification deep link payload</param>
    [HttpGet("{alertId}")]
    public ActionResult<WeatherAlert> GetAlertById(string alertId)
    {
        var alert = _alertService.GetAlertById(alertId);

        if (alert == null)
        {
            return NotFound(new { error = $"Alert with ID '{alertId}' not found." });
        }

        return Ok(alert);
    }

    /// <summary>
    /// Gets all currently active alerts in the system.
    /// </summary>
    [HttpGet("active")]
    public ActionResult<IEnumerable<WeatherAlert>> GetActiveAlerts()
    {
        var alerts = _alertService.GetActiveAlerts();
        return Ok(alerts);
    }
}
