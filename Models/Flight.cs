namespace SkyFlowAir.Models;

public class Flight
{
    public int FlightId { get; set; }
    public string? FlightNumber { get; set; }
    public int OriginAirportId { get; set; }
    public Airport? OriginAirport { get; set; }
    public int DestinationAirportId { get; set; }
    public Airport? DestinationAirport { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public int AircraftId { get; set; }
    public Aircraft? Aircraft { get; set; }
    public int Capacity { get; set; }
    public int CurrentOccupancy { get; set; }
    public string? Status { get; set; } // Scheduled, Boarded, Departed
    public int? GateAgentId { get; set; }
    public User? GateAgent { get; set; }
}

