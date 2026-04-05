using Dapper;
using Npgsql;
using SkyFlowAir.Interfaces;
using SkyFlowAir.Models;
using System.Data;
using System.Collections.Generic;
using System.Linq;

namespace SkyFlowAir.Repositories;

public class StaffAssignmentRepository : IDataRepository<StaffAssignment>
{
    private readonly string _connectionString = "Host=localhost;Database=skyflow_air;Username=postgres;Password=root";

    public async Task<IEnumerable<StaffAssignment>> GetAllAsync()
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"SELECT sa.*, u.*, f.* 
                            FROM StaffAssignments sa
                            LEFT JOIN Users u ON sa.UserId = u.UserId
                            LEFT JOIN Flights f ON sa.FlightId = f.FlightId";
        var assignmentsDict = new Dictionary<int, StaffAssignment>();
        await conn.QueryAsync<StaffAssignment, User, Flight, StaffAssignment>(sql, (sa, user, flight) => 
        {
            if (!assignmentsDict.TryGetValue(sa.AssignmentId, out var assignment))
            {
                assignment = sa;
                assignmentsDict.Add(sa.AssignmentId, assignment);
            }
            assignment.User = user;
            assignment.Flight = flight;
            return assignment;
        }, splitOn: "UserId,FlightId");
        return assignmentsDict.Values;
    }

    public async Task<StaffAssignment?> GetByIdAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"SELECT sa.*, u.*, f.* 
                            FROM StaffAssignments sa
                            LEFT JOIN Users u ON sa.UserId = u.UserId
                            LEFT JOIN Flights f ON sa.FlightId = f.FlightId
                            WHERE sa.AssignmentId = @Id";
        var dict = new Dictionary<int, StaffAssignment>();
        await conn.QueryAsync<StaffAssignment, User, Flight, StaffAssignment>(sql, (sa, user, flight) =>
        {
            sa.User = user;
            sa.Flight = flight;
            dict[sa.AssignmentId] = sa;
            return sa;
        }, new { Id = id }, splitOn: "UserId,FlightId");
        return dict.Values.FirstOrDefault();
    }

    public async Task<int> AddAsync(StaffAssignment entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"INSERT INTO StaffAssignments (UserId, FlightId) VALUES (@UserId, @FlightId) RETURNING AssignmentId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> UpdateAsync(StaffAssignment entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"UPDATE StaffAssignments SET UserId = @UserId, FlightId = @FlightId WHERE AssignmentId = @AssignmentId RETURNING AssignmentId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = "DELETE FROM StaffAssignments WHERE AssignmentId = @Id RETURNING AssignmentId";
        return await conn.QuerySingleAsync<int>(sql, new { Id = id });
    }

    public async Task<IEnumerable<dynamic>> GetAgentFlightsAsync(int agentId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"SELECT f.FlightId, f.FlightNumber, a1.AirportCode || ' - ' || a2.AirportCode AS Route,
                           f.DepartureTime, f.ArrivalTime, f.Status, f.CurrentOccupancy, f.Capacity, f.AircraftId,
                           COUNT(b.BookingId) as PassengerCount, COUNT(CASE WHEN b.CheckInTime IS NOT NULL THEN 1 END) as CheckedInCount
                    FROM StaffAssignments sa
                    INNER JOIN Flights f ON sa.FlightId = f.FlightId
                    LEFT JOIN Airports a1 ON f.OriginAirportId = a1.AirportId
                    LEFT JOIN Airports a2 ON f.DestinationAirportId = a2.AirportId
                    LEFT JOIN Bookings b ON f.FlightId = b.FlightId
                    WHERE sa.UserId = @AgentId
                    GROUP BY f.FlightId, f.FlightNumber, a1.AirportCode, a2.AirportCode, f.DepartureTime, f.ArrivalTime, f.Status, f.CurrentOccupancy, f.Capacity, f.AircraftId
                    ORDER BY f.DepartureTime";
        var results = await conn.QueryAsync(sql, new { AgentId = agentId });
        foreach (var r in results)
        {
            Console.WriteLine($"QUERY RESULT: FlightId={r.FlightId}, FlightNumber={r.FlightNumber ?? "null"}, Route={r.Route ?? "null"}, Dep={r.DepartureTime}, Passengers={r.PassengerCount}");
        }
        return results;
    }

    public async Task<StaffAssignment?> GetByUserAndFlightAsync(int userId, int flightId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"SELECT sa.*, u.*, f.* 
                            FROM StaffAssignments sa
                            LEFT JOIN Users u ON sa.UserId = u.UserId
                            LEFT JOIN Flights f ON sa.FlightId = f.FlightId
                            WHERE sa.UserId = @UserId AND sa.FlightId = @FlightId";
        var dict = new Dictionary<int, StaffAssignment>();
        await conn.QueryAsync<StaffAssignment, User, Flight, StaffAssignment>(sql, (sa, user, flight) =>
        {
            sa.User = user;
            sa.Flight = flight;
            dict[sa.AssignmentId] = sa;
            return sa;
        }, new { UserId = userId, FlightId = flightId }, splitOn: "UserId,FlightId");
        return dict.Values.FirstOrDefault();
    }
}

