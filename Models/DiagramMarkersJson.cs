using System.Text.Json;

// Inside JobCard class:
//public string? DiagramMarkersJson { get; set; }

public class VehicleDiagramMarker
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string ZoneLabel { get; set; } = string.Empty;
    public string Code { get; set; } = "D"; // B, C, E, D, S, M, DM
    public double XPercent { get; set; }
    public double YPercent { get; set; }
}