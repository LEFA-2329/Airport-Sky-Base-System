using Dapper;
using Npgsql;
using SkyFlowAir.Models;
using System.Data;
using SkyFlowAir.Interfaces;

namespace SkyFlowAir.Repositories;

public class BookingRepository : IDataRepository<Booking>
{
    private readonly string _connectionString = "Host=localhost;Database=skyflow_air;Username=postgres;Password=root";

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QueryAsync<Booking>("SELECT * FROM Bookings");
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QuerySingleOrDefaultAsync<Booking>("SELECT * FROM Bookings WHERE BookingId = @Id", new { Id = id });
    }

    public async Task<int> AddAsync(Booking entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"INSERT INTO Bookings (FlightId, PassengerId, SeatNumber, BookingStatus, BookingDate, CheckInTime, BoardingTime) 
                    VALUES (@FlightId, @PassengerId, @SeatNumber, @BookingStatus, @BookingDate, @CheckInTime, @BoardingTime) RETURNING BookingId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> UpdateAsync(Booking entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"UPDATE Bookings SET FlightId = @FlightId, PassengerId = @PassengerId, SeatNumber = @SeatNumber, 
                    BookingStatus = @BookingStatus, BookingDate = @BookingDate, CheckInTime = @CheckInTime, BoardingTime = @BoardingTime 
                    WHERE BookingId = @BookingId RETURNING BookingId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = "DELETE FROM Bookings WHERE BookingId = @Id RETURNING BookingId";
        return await conn.QuerySingleAsync<int>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Booking>> GetByFlightIdAsync(int flightId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"SELECT b.*, p.PassportNumber, p.ContactNumber, u.FirstName, u.LastName 
                    FROM Bookings b 
                    LEFT JOIN Passengers p ON b.PassengerId = p.PassengerId
                    LEFT JOIN Users u ON p.UserId = u.UserId
                    WHERE b.FlightId = @FlightId";
        return await conn.QueryAsync<Booking>(sql, new { FlightId = flightId });
    }

    public async Task<IEnumerable<dynamic>> GetAgentFlightsAsync(int agentId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"SELECT f.FlightId, f.FlightNumber, a1.AirportCode || ' - ' || a2.AirportCode AS Route,
                           f.DepartureTime, f.Status, COUNT(b.BookingId) as PassengerCount,
                           COUNT(CASE WHEN b.CheckInTime IS NOT NULL THEN 1 END) as CheckedInCount
                    FROM Flights f 
                    LEFT JOIN Airports a1 ON f.OriginAirportId = a1.AirportId
                    LEFT JOIN Airports a2 ON f.DestinationAirportId = a2.AirportId
                    LEFT JOIN Bookings b ON f.FlightId = b.FlightId
                    WHERE f.GateAgentId = @AgentId
                    GROUP BY f.FlightId, f.FlightNumber, a1.AirportCode, a2.AirportCode, f.DepartureTime, f.Status
                    ORDER BY f.DepartureTime";
        return (await conn.QueryAsync(sql, new { AgentId = agentId })).ToList();
    }

    public async Task<int> CheckInPassengerAsync(int bookingId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"UPDATE Bookings SET BookingStatus = 'CheckedIn', CheckInTime = NOW() WHERE BookingId = @BookingId RETURNING BookingId";
        return await conn.QuerySingleAsync<int>(sql, new { BookingId = bookingId });
    }



    public async Task<int> BoardPassengerAsync(int bookingId, int flightId)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();
        try
        {
            // Update booking
            var sql1 = @"UPDATE Bookings SET BookingStatus = 'Boarded', BoardingTime = NOW() WHERE BookingId = @BookingId RETURNING BookingId";
            await conn.QuerySingleAsync<int>(sql1, new { BookingId = bookingId }, transaction);

            // Update flight occupancy
            var sql2 = @"UPDATE Flights SET CurrentOccupancy = CurrentOccupancy + 1 WHERE FlightId = @FlightId RETURNING FlightId";
            await conn.QuerySingleAsync<int>(sql2, new { FlightId = flightId }, transaction);

            await transaction.CommitAsync();
            return 1;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }



    public async Task<IEnumerable<Booking>> FindBookingsByPassportAndFlightAsync(string passportNumber, int flightId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"SELECT b.* FROM Bookings b 
                    INNER JOIN Passengers p ON b.PassengerId = p.PassengerId
                    WHERE p.PassportNumber = @PassportNumber AND b.FlightId = @FlightId";
        return (await conn.QueryAsync<Booking>(sql, new { PassportNumber = passportNumber, FlightId = flightId })).ToList();
    }



    public async Task<Booking?> FindUniqueBookingByPassportAndFlightAsync(string passportNumber, int flightId)
    {
        var bookings = await FindBookingsByPassportAndFlightAsync(passportNumber, flightId);
        if (bookings.Count() > 1)
        {
            Console.WriteLine($"Warning: Multiple bookings found for passport {passportNumber}. Using first.");
        }
        return bookings.FirstOrDefault();
    }


}

