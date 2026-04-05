namespace SkyFlowAir.Models;

public class StaffDetail
{
    public int StaffId { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int YearsOfExperience { get; set; }
    public string? Status { get; set; }
}

