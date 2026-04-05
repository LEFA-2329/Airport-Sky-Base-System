namespace SkyFlowAir.Models;

public class Aircraft
{
    public int AircraftId { get; set; }
    public string? AircraftType { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? Manufacturer { get; set; }
    public int Capacity { get; set; }
    public string? Status { get; set; }
}

