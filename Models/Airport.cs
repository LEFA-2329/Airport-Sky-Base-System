using System.ComponentModel.DataAnnotations;

namespace SkyFlowAir.Models;

public class Airport
{
    public int AirportId { get; set; }
    public string? AirportCode { get; set; }
    public string? AirportName { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
}

