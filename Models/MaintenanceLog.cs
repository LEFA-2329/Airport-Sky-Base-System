namespace SkyFlowAir.Models;

public class MaintenanceLog
{
    public int MaintenanceId { get; set; }
    public int AircraftId { get; set; }
    public Aircraft? Aircraft { get; set; }
    public DateTime PerformedAt { get; set; }
    public string? Details { get; set; }
}

