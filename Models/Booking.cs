namespace SkyFlowAir.Models;

public class Booking
{
    public int BookingId { get; set; }
    public int FlightId { get; set; }
    public Flight? Flight { get; set; }
    public int PassengerId { get; set; }
    public Passenger? Passenger { get; set; }
    public string? SeatNumber { get; set; }
    public string? BookingStatus { get; set; } // Booked, CheckedIn, Boarded
    public DateTime BookingDate { get; set; }
    public DateTime? CheckInTime { get; set; }
    public DateTime? BoardingTime { get; set; }
}

