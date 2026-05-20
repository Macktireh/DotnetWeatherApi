namespace WeatherApi.Models;

/// <summary>
/// Represents a weather alert from the weather API.
/// </summary>
public class WeatherAlert
{
    public string AlertId { get; set; } = Guid.NewGuid().ToString();
    public string Headline { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty; // Moderate, Severe, Extreme
    public string EventType { get; set; } = string.Empty;
    public string Areas { get; set; } = string.Empty;
    public DateTime Effective { get; set; }
    public DateTime Expires { get; set; }
    public double? Lat { get; set; }
    public double? Lon { get; set; }
}

/// <summary>
/// Response from the weather API alerts endpoint.
/// </summary>
public class AlertsApiResponse
{
    public AlertLocation? location { get; set; }
    public AlertsWrapper? alerts { get; set; }
}

public class AlertLocation
{
    public string name { get; set; } = string.Empty;
    public string region { get; set; } = string.Empty;
    public string country { get; set; } = string.Empty;
    public double lat { get; set; }
    public double lon { get; set; }
}

public class AlertsWrapper
{
    public List<AlertItem> alert { get; set; } = new();
}

public class AlertItem
{
    public string headline { get; set; } = string.Empty;
    public string msgtype { get; set; } = string.Empty;
    public string severity { get; set; } = string.Empty;
    public string urgency { get; set; } = string.Empty;
    public string areas { get; set; } = string.Empty;
    public string category { get; set; } = string.Empty;
    public string certainty { get; set; } = string.Empty;
    public string @event { get; set; } = string.Empty;
    public string note { get; set; } = string.Empty;
    public string effective { get; set; } = string.Empty;
    public string expires { get; set; } = string.Empty;
    public string desc { get; set; } = string.Empty;
    public string instruction { get; set; } = string.Empty;
}
