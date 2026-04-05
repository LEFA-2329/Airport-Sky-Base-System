namespace SkyFlowAir.Models;

public class Baggage
{
    public int BaggageId { get; set; }
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }
    public decimal Weight { get; set; }
    public string? Status { get; set; }
}

