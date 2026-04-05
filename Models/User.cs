using System.ComponentModel.DataAnnotations;

namespace SkyFlowAir.Models;

public class User
{
    public int UserId { get; set; }
    [Required]
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    [Required]
    public string Role { get; set; } = string.Empty; // Admin, GateAgent
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime CreatedAt { get; set; }
}

