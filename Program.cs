using SkyFlowAir.Models;
using SkyFlowAir.Repositories;
using Spectre.Console;
using BCrypt.Net;

class Program
{
    static async Task Main(string[] args)
    {
        AnsiConsole.Markup("[bold blue]SkyFlow-Air Terminal Manager[/]");
        AnsiConsole.MarkupLine("[dim]=============================[/]");

        var userRepo = new UserRepository();

        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Choose:")
                .AddChoices("Login", "Register"));

        if (choice == "Register")
        {
            Console.Clear();
            var newUser = new User();
            newUser.Username = AnsiConsole.Ask<string>("Username:");
            var plainPw = PasswordReader.ReadPassword();
            newUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPw);
            newUser.Role = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Role:")
                    .AddChoices("Admin", "GateAgent"));
            newUser.Email = AnsiConsole.Ask<string>("Email (optional):");
            newUser.FirstName = AnsiConsole.Ask<string>("First name:");
            newUser.LastName = AnsiConsole.Ask<string>("Last name:");
            
            try
            {
                await userRepo.AddAsync(newUser);
                AnsiConsole.MarkupLine("[green]User registered![/]");
            }
            catch
            {
                AnsiConsole.MarkupLine("[red]Registration failed (dup username?).[/]");
            }
            return;
        }

        // Login
        while (true)
        {
            AnsiConsole.Markup("[yellow]Username: [/]");
            string? username = Console.ReadLine();
            AnsiConsole.Markup("[yellow]Password: [/]");
            string? password = PasswordReader.ReadPassword();
            
            var plainPw = password ?? "";
            var user = await userRepo.AuthenticateAsync(username ?? "", plainPw);
            
            if (user != null)
            {
                AnsiConsole.MarkupLine($"[green]Logged in as {user.Username} ({user.Role})[/]");
                
                if (user.Role == "Admin")
                {
                    Console.Clear();
                    var admin = new Admin();
                    await admin.RunDashboardAsync(userRepo, new FlightRepository());
                }
                else if (user.Role == "GateAgent")
                {
                    Console.Clear();
                    var flightRepo = new FlightRepository();
                    var bookingRepo = new BookingRepository();
                    var passengerRepo = new PassengerRepository();
                    var staffRepo = new StaffAssignmentRepository();
                    var notificationRepo = new NotificationRepository();
                    var agent = new GateAgent(flightRepo, bookingRepo, passengerRepo, staffRepo, notificationRepo);
                    await agent.RunDashboardAsync(user.UserId);
                }
                break;
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Invalid credentials[/]");
            }
        }
        
        Console.ReadKey();
    }

    static class PasswordReader
    {
        public static string ReadPassword()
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
    }
}

