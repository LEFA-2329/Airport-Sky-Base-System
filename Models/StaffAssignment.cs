namespace SkyFlowAir.Models;

public class StaffAssignment
{
    public int AssignmentId { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int FlightId { get; set; }
    public Flight? Flight { get; set; }
    public DateTime AssignedDate { get; set; }
}

