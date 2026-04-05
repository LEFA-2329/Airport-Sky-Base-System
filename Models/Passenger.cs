namespace SkyFlowAir.Models;

public class Passenger
{
    public int PassengerId { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string? PassportNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? Nationality { get; set; }
    public string? ContactNumber { get; set; }
}

