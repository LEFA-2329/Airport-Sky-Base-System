using System;
using System.Linq;
using System.Collections.Generic;
using Spectre.Console;
using SkyFlowAir.Models;
using SkyFlowAir.Repositories;

namespace SkyFlowAir.Models;

public class GateAgent : User
{
    private readonly FlightRepository _flightRepo;
    private readonly BookingRepository _bookingRepo;
    private readonly PassengerRepository _passengerRepo;
    private readonly StaffAssignmentRepository _staffRepo;
    private readonly NotificationRepository _notificationRepo;

    public GateAgent(FlightRepository flightRepo, BookingRepository bookingRepo, PassengerRepository passengerRepo, StaffAssignmentRepository staffRepo, NotificationRepository notificationRepo)
    {
        _flightRepo = flightRepo;
        _bookingRepo = bookingRepo;
        _passengerRepo = passengerRepo;
        _staffRepo = staffRepo;
        _notificationRepo = notificationRepo;
    }

    public async Task RunDashboardAsync(int agentId)
    {
        while (true)
        {
            var selection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold green]Gate Agent Dashboard[/]")
                    .AddChoices("1. Flight Manifest", "2. View Agents & Assignments", "3. Passenger Check-in", "4. Boarding Gate", "Logout"));

            switch (selection)
            {
                case "1. Flight Manifest":
                    await ShowFlightManifestAsync(agentId);
                    break;
                case "2. View Agents & Assignments":
                    await ViewAgentsAssignmentsAsync();
                    break;
                case "3. Passenger Check-in":
                    await PerformCheckInAsync();
                    break;
                case "4. Boarding Gate":
                    await PerformBoardingAsync();
                    break;
                case "Logout":
                    return;
            }

            AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
            Console.ReadKey();
        }
    }

    private async Task ShowFlightManifestAsync(int agentId)
    {
        try
        {
            AnsiConsole.MarkupLine("[blue]Assigned Flights for Agent ID {0}[/]", agentId);
            var assignments = await _staffRepo.GetAllAsync();
            var agentAssignments = assignments.Where(a => a.UserId == agentId).ToList();

            if (!agentAssignments.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No flights assigned.[/]");
                return;
            }

            var table = new Table()
                .AddColumn(new TableColumn("ID"))
                .AddColumn(new TableColumn("Flight#"))
                .AddColumn(new TableColumn("Origin"))
                .AddColumn(new TableColumn("Dest"))
                .AddColumn(new TableColumn("Aircraft"))
                .AddColumn(new TableColumn("Dep"))
                .AddColumn(new TableColumn("Arr"))
                .AddColumn(new TableColumn("Status"))
                .AddColumn(new TableColumn("Occupancy"))
                .AddColumn(new TableColumn("Passengers"))
                .AddColumn(new TableColumn("Checked-in"));

            foreach (var assignment in agentAssignments)
            {
                if (assignment.Flight == null)
                {
                    table.AddRow("N/A", "N/A", "N/A", "N/A", "N/A", "N/A", "N/A", "N/A", "N/A", "N/A", "N/A");
                    continue;
                }

                string id = assignment.Flight.FlightId.ToString();
                string flightNum = assignment.Flight.FlightNumber ?? "N/A";
                string origin = assignment.Flight.OriginAirport?.AirportCode ?? "N/A";
                string dest = assignment.Flight.DestinationAirport?.AirportCode ?? "N/A";
                string aircraft = assignment.Flight.AircraftId.ToString();
                string dep = assignment.Flight.DepartureTime.ToString("HH:mm");
                string arr = assignment.Flight.ArrivalTime.ToString("HH:mm");
                string status = assignment.Flight.Status ?? "N/A";
                string occupancy = $"{assignment.Flight.CurrentOccupancy}/{assignment.Flight.Capacity}";
                string passCount = "0";
                string checkedIn = "0";

                table.AddRow(id, flightNum, origin, dest, aircraft, dep, arr, status, occupancy, passCount, checkedIn);
            }
            AnsiConsole.Write(table);
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error loading flights: {ex.Message}[/]");
        }
    }

    private async Task ViewAgentsAssignmentsAsync()
    {
        try
        {
            var assignments = await _staffRepo.GetAllAsync();
            var agentAssignments = assignments.Where(a => a.User != null && a.User.Role == "GateAgent").ToList();
            if (!agentAssignments.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No Gate Agent assignments.[/]");
                return;
            }

            var table = new Table()
                .AddColumn(new TableColumn("Agent"))
                .AddColumn(new TableColumn("Flight#"))
                .AddColumn(new TableColumn("Dep"));

            foreach (var a in agentAssignments)
            {
                string userName = a.User?.Username ?? "N/A";
                string userId = a.User?.UserId.ToString() ?? "N/A";
                table.AddRow($"{userName} ({userId})", a.Flight?.FlightNumber ?? "N/A", a.Flight?.DepartureTime.ToString("HH:mm") ?? "N/A");
            }
            AnsiConsole.Write(table);
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error loading assignments: {ex.Message}[/]");
        }
    }

    private async Task PerformCheckInAsync()
    {
        try
        {
            var flightNum = AnsiConsole.Ask<string>("Flight number:");
            var searchTerm = AnsiConsole.Ask<string>("Passenger ID or passport number:");

            var flights = await _flightRepo.GetAllAsync();
            var flight = flights.FirstOrDefault(f => f.FlightNumber == flightNum);
            if (flight == null)
            {
                AnsiConsole.MarkupLine("[red]Flight not found.[/]");
                return;
            }

            Booking? booking = null;
            if (int.TryParse(searchTerm, out int passengerId))
            {
                var bookings = await _bookingRepo.GetByFlightIdAsync(flight.FlightId);
                booking = bookings.FirstOrDefault(b => b.PassengerId == passengerId);
            }
            else
            {
                booking = await _bookingRepo.FindUniqueBookingByPassportAndFlightAsync(searchTerm, flight.FlightId);
            }

            if (booking == null)
            {
                AnsiConsole.MarkupLine("[red]Passenger not found.[/]");
                return;
            }

            AnsiConsole.MarkupLine("[cyan]Passenger found[/]");
            AnsiConsole.MarkupLine($"Booking {booking.BookingId}, Status: {booking.BookingStatus}");
            var confirm = AnsiConsole.Confirm("Update to checked-in?");
            if (confirm)
            {
                await _bookingRepo.CheckInPassengerAsync(booking.BookingId);
                AnsiConsole.MarkupLine("[green]Check-in successful![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]Cancelled.[/]");
            }
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Check-in error: {ex.Message}[/]");
        }
    }

    private async Task PerformBoardingAsync()
    {
        try
        {
            var flightNum = AnsiConsole.Ask<string>("Flight number:");
            var searchTerm = AnsiConsole.Ask<string>("Passenger ID or passport number:");

            var flights = await _flightRepo.GetAllAsync();
            var flight = flights.FirstOrDefault(f => f.FlightNumber == flightNum);
            if (flight == null)
            {
                AnsiConsole.MarkupLine("[red]Flight not found.[/]");
                return;
            }

            Booking? booking = null;
            if (int.TryParse(searchTerm, out int passengerId))
            {
                var bookings = await _bookingRepo.GetByFlightIdAsync(flight.FlightId);
                booking = bookings.FirstOrDefault(b => b.PassengerId == passengerId);
            }
            else
            {
                booking = await _bookingRepo.FindUniqueBookingByPassportAndFlightAsync(searchTerm, flight.FlightId);
            }

            if (booking == null)
            {
                AnsiConsole.MarkupLine("[red]Passenger not found.[/]");
                return;
            }

            AnsiConsole.MarkupLine("[cyan]Passenger found[/]");
            AnsiConsole.MarkupLine($"Booking {booking.BookingId}, Status: {booking.BookingStatus}");
            var confirm = AnsiConsole.Confirm("Update to boarded?");
            if (confirm)
            {
                await _bookingRepo.BoardPassengerAsync(booking.BookingId, flight.FlightId);
                AnsiConsole.MarkupLine("[green]Boarding successful![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]Cancelled.[/]");
            }
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Boarding error: {ex.Message}[/]");
        }
    }
}

