using Spectre.Console;
using SkyFlowAir.Repositories;
using SkyFlowAir.Models;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using BCrypt.Net;

namespace SkyFlowAir.Models;

public class Admin : User
{
    public async Task RunDashboardAsync(SkyFlowAir.Repositories.UserRepository userRepo, SkyFlowAir.Repositories.FlightRepository flightRepo)
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("[bold green]Admin Dashboard[/]")
                    .AddChoices("1. Manage Flights", "2. System Oversight", "3. Staff Management", "4. Passenger Management", "Logout"));

            switch (choice)
            {
                case "1. Manage Flights":
                    await ManageFlightsAsync(flightRepo);
                    break;
                case "2. System Oversight":
                    await SystemOversightAsync(flightRepo);
                    break;
                case "3. Staff Management":
                    await StaffManagementAsync(userRepo);
                    break;
                case "4. Passenger Management":
                    await PassengerManagementAsync(userRepo);
                    break;
                case "Logout":
                    return;
            }
        }
    }

    private static async Task ManageFlightsAsync(SkyFlowAir.Repositories.FlightRepository repo)
    {
        var op = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Manage Flights")
                .AddChoices("List", "Create Booking", "Create", "Edit", "Delete", "Assign Agent", "Back"));

        try
        {
            switch (op)
            {
                case "List":
                    var flights = await repo.GetAllAsync();
                    DisplayFlightsTable(flights);
                    break;
                case "Create Booking":
                    await CreateBookingAsync();
                    break;
                case "Create":
                    AnsiConsole.MarkupLine("[yellow]Available Airports:[/]");
                    AnsiConsole.MarkupLine("1: JNB, 2: CPT, 3: DUR");
                    AnsiConsole.MarkupLine("[yellow]Aircraft:[/]");
                    AnsiConsole.MarkupLine("1: ZS-SKY1 (180), 2: ZS-SKY2 (150)");
                    var newFlight = ReadFlightInput();
                    await repo.AddAsync(newFlight);
                    AnsiConsole.MarkupLine("[green]Flight created![/]");
                    break;
                case "Edit":
                    var id = AnsiConsole.Ask<int>("Flight ID to edit:");
                    var flight = await repo.GetByIdAsync(id);
                    if (flight != null)
                    {
                        flight.FlightNumber = AnsiConsole.Ask<string>("Flight Number (current: " + flight.FlightNumber + "):", flight.FlightNumber ?? "");
                        await repo.UpdateAsync(flight);
                        AnsiConsole.MarkupLine("[green]Flight updated![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Flight not found[/]");
                    }
                    break;
                case "Delete":
                    id = AnsiConsole.Ask<int>("Flight ID to delete:");
                    await repo.DeleteAsync(id);
                    AnsiConsole.MarkupLine("[green]Flight deleted![/]");
                    break;
                case "Assign Agent":
                    await AssignAgentToFlightAsync(repo);
                    break;
            }
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
        }
    }

    private static async Task CreateBookingAsync()
    {
        try
        {
            var passengerRepoLocal = new PassengerRepository();
            var passengers = (await passengerRepoLocal.GetAllAsync()).ToList();
            if (!passengers.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No passengers. Create in Passenger Management.[/]");
                return;
            }
            var userRepoLocal = new UserRepository();
            AnsiConsole.MarkupLine("[cyan]Passengers:[/]");
            foreach (var p in passengers)
            {
                var user = await userRepoLocal.GetByIdAsync(p.UserId);
                AnsiConsole.MarkupLine($"{p.PassengerId}: {user?.FirstName ?? ""} {user?.LastName ?? ""} (Passport: {p.PassportNumber ?? "N/A"})");
            }
            var passengerId = AnsiConsole.Ask<int>("Passenger ID (PassengerId):");

            var flightRepo = new FlightRepository();
            var flights = await flightRepo.GetAllAsync();
            if (!flights.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No flights. Create first.[/]");
                return;
            }
            AnsiConsole.MarkupLine("[cyan]Flights:[/]");
            foreach (var f in flights)
            {
                AnsiConsole.MarkupLine($"{f.FlightId}: {f.FlightNumber} ({f.OriginAirport?.AirportCode}-{f.DestinationAirport?.AirportCode})");
            }
            var flightId = AnsiConsole.Ask<int>("Flight ID:");

            var seat = AnsiConsole.Ask<string>("Seat Number:");
            var bookingRepo = new BookingRepository();
            var booking = new Booking
            {
                PassengerId = passengerId,
                FlightId = flightId,
                SeatNumber = seat,
                BookingStatus = "Confirmed",
                BookingDate = DateTime.Now
            };
            var bookingId = await bookingRepo.AddAsync(booking);
            AnsiConsole.MarkupLine($"[green]Booking {bookingId} created! Passenger assigned to flight.[/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
        }
    }

    private static async Task AssignAgentToFlightAsync(SkyFlowAir.Repositories.FlightRepository flightRepo)
    {
        try
        {
            var flights = await flightRepo.GetAllAsync();
            DisplayFlightsTable(flights);
            var flightId = AnsiConsole.Ask<int>("Flight ID to assign:");
            var flight = await flightRepo.GetByIdAsync(flightId);
            if (flight == null)
            {
                AnsiConsole.MarkupLine("[red]Flight not found![/]");
                return;
            }

            var userRepo = new SkyFlowAir.Repositories.UserRepository();
            var agents = (await userRepo.GetAllAsync()).Where(u => u.Role == "GateAgent").ToList();
            if (!agents.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No Gate Agents found. Create some first.[/]");
                return;
            }

            AnsiConsole.MarkupLine($"[cyan]Current agent for {flight.FlightNumber}: {flight.GateAgent?.Username ?? "None"}[/]");
            AnsiConsole.MarkupLine("[yellow]Gate Agents:[/]");
            foreach (var a in agents)
            {
                AnsiConsole.MarkupLine($"{a.UserId}: {a.Username} ({a.FirstName} {a.LastName})");
            }

            var agentIdInput = AnsiConsole.Ask<int>("Gate Agent ID (or 0 for none):");
            flight.GateAgentId = agentIdInput == 0 ? null : agentIdInput;

            if (flight.GateAgentId.HasValue && !agents.Any(a => a.UserId == flight.GateAgentId.Value))
            {
                AnsiConsole.MarkupLine("[red]Invalid Agent ID![/]");
                return;
            }

            await flightRepo.UpdateAsync(flight);
            if (flight.GateAgentId.HasValue)
            {
                var staffRepo = new StaffAssignmentRepository();
                var assignment = new StaffAssignment { UserId = flight.GateAgentId.Value, FlightId = flight.FlightId };
                await staffRepo.AddAsync(assignment);
            }
            AnsiConsole.MarkupLine($"[green]Flight {flight.FlightNumber} assigned to agent {flight.GateAgentId?.ToString() ?? "none"}![/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
        }
    }

    private static async Task SystemOversightAsync(SkyFlowAir.Repositories.FlightRepository repo)
    {
        var flights = await repo.GetAllAsync();
        DisplayFlightsTable(flights);
        // More views
    }

    private static async Task StaffManagementAsync(SkyFlowAir.Repositories.UserRepository repo)
    {
        var op = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Staff Management")
                .AddChoices("List Users", "Create Staff", "Back"));

        switch (op)
        {
            case "List Users":
                var users = await repo.GetAllAsync();
                DisplayUsersTable(users);
                break;
            case "Create Staff":
                var newStaff = new User
                {
                    Username = AnsiConsole.Ask<string>("Username:"),
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("defaultpass"),
                    Role = "GateAgent",
                    FirstName = AnsiConsole.Ask<string>("First name:"),
                    LastName = AnsiConsole.Ask<string>("Last name:"),
                    Email = AnsiConsole.Ask<string>("Email (optional):")
                };
                await repo.AddAsync(newStaff);
                AnsiConsole.MarkupLine("[green]Staff GateAgent created![/]");
                break;
        }
    }

    private static async Task PassengerManagementAsync(SkyFlowAir.Repositories.UserRepository userRepo)
    {
        var op = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Passenger Management")
                .AddChoices("Create Passenger", "Back"));

        switch (op)
        {
            case "Create Passenger":
                var newUser = new User
                {
                    Username = $"pass{DateTime.Now.Ticks}", // Auto-generate, no login needed
                    PasswordHash = "", // No password for passengers
                    Role = "Passenger",
                    FirstName = AnsiConsole.Ask<string>("First name:"),
                    LastName = AnsiConsole.Ask<string>("Last name:"),
                    Email = AnsiConsole.Ask<string>("Email (optional):")
                };
                var userId = await userRepo.AddAsync(newUser);
                var passRepo = new PassengerRepository();
                var passenger = new Passenger
                {
                    UserId = userId, // Get the actual ID
                    PassportNumber = AnsiConsole.Ask<string>("Passport number:"),
                    DateOfBirth = AnsiConsole.Ask<DateTime>("Date of birth:"),
                    Nationality = AnsiConsole.Ask<string>("Nationality:"),
                    ContactNumber = AnsiConsole.Ask<string>("Contact number:")
                };
                await passRepo.AddAsync(passenger);
                AnsiConsole.MarkupLine($"[green]Passenger created successfully! UserId: {userId}[/]");
                break;
        }
    }

    private static string ReadPassword()
    {
        string password = "";
        ConsoleKeyInfo info = Console.ReadKey(true);
        while (info.Key != ConsoleKey.Enter)
        {
            if (info.Key != ConsoleKey.Backspace)
            {
                Console.Write("*");
                password += info.KeyChar;
            }
            else if (info.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password = password[0..^1];
                Console.Write("\b \b");
            }
            info = Console.ReadKey(true);
        }
        Console.WriteLine();
        return password;
    }

    private static Flight ReadFlightInput()
    {
        var gateRepo = new UserRepository(); // Temp for IDs
        var agents = gateRepo.GetAllAsync().Result.Where(u => u.Role == "GateAgent").ToList();
        AnsiConsole.MarkupLine("[yellow]Gate Agents:[/]");
        foreach (var a in agents)
            AnsiConsole.MarkupLine($"{a.UserId}: {a.Username} ({a.FirstName} {a.LastName})");

        return new Flight
        {
            FlightNumber = AnsiConsole.Ask<string>("Flight Number:"),
            OriginAirportId = AnsiConsole.Ask<int>("Origin Airport ID (1-3):"),
            DestinationAirportId = AnsiConsole.Ask<int>("Dest Airport ID (1-3):"),
            DepartureTime = AnsiConsole.Ask<DateTime>("Departure (yyyy-MM-dd HH:mm):"),
            ArrivalTime = AnsiConsole.Ask<DateTime>("Arrival (yyyy-MM-dd HH:mm):"),
            AircraftId = AnsiConsole.Ask<int>("Aircraft ID (1-2):"),
            Capacity = AnsiConsole.Ask<int>("Capacity:"),
            GateAgentId = AnsiConsole.Ask<int>("Gate Agent ID (or 0):"),
        };
    }

    private static void DisplayFlightsTable(IEnumerable<Flight> flights)
    {
        var table = new Table().AddColumns("ID", "Flight#", "Origin", "Dest", "Dep", "Status", "Occupancy");
        foreach (var f in flights)
        {
            table.AddRow(f.FlightId.ToString(), f.FlightNumber ?? "", f.OriginAirport?.AirportCode ?? "", 
                         f.DestinationAirport?.AirportCode ?? "", f.DepartureTime.ToString("HH:mm"), f.Status ?? "", 
                         $"{f.CurrentOccupancy}/{f.Capacity}");
        }
        AnsiConsole.Write(table);
    }

    private static void DisplayUsersTable(IEnumerable<User> users)
    {
        var table = new Table().AddColumns("ID", "Username", "Role", "Email");
        foreach (var u in users)
        {
            table.AddRow(u.UserId.ToString(), u.Username, u.Role, u.Email ?? "");
        }
        AnsiConsole.Write(table);
    }
}

