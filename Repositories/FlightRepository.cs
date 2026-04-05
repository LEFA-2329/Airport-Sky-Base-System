using Dapper;
using Npgsql;
using SkyFlowAir.Interfaces;
using SkyFlowAir.Models;
using System.Data;

namespace SkyFlowAir.Repositories;

public class FlightRepository : IDataRepository<Flight>
{
    private readonly string _connectionString = "Host=localhost;Database=skyflow_air;Username=postgres;Password=root";

    public async Task<IEnumerable<Flight>> GetAllAsync()
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"SELECT f.*, o.*, d.* 
                            FROM Flights f 
                            LEFT JOIN Airports o ON f.OriginAirportId = o.AirportId 
                            LEFT JOIN Airports d ON f.DestinationAirportId = d.AirportId";
        var flights = await conn.QueryAsync<Flight, Airport, Airport, Flight>(sql, (flight, origin, dest) => 
        {
            flight.OriginAirport = origin;
            flight.DestinationAirport = dest;
            return flight;
        }, splitOn: "AirportId, AirportId");
        return flights;
    }

    public async Task<Flight?> GetByIdAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"SELECT f.*, o.*, d.* 
                            FROM Flights f 
                            LEFT JOIN Airports o ON f.OriginAirportId = o.AirportId 
                            LEFT JOIN Airports d ON f.DestinationAirportId = d.AirportId 
                            WHERE f.FlightId = @Id";
        var flightDict = new Dictionary<int, Flight>();
        await conn.QueryAsync<Flight, Airport, Airport, Flight>(sql, (flight, origin, dest) =>
        {
            if (!flightDict.TryGetValue(flight.FlightId, out var f))
            {
                f = flight;
                f.OriginAirport = origin;
                f.DestinationAirport = dest;
                flightDict.Add(f.FlightId, f);
            }
            return f;
        }, new { Id = id }, splitOn: "AirportId,AirportId");
        return flightDict.Values.FirstOrDefault();
    }

    public async Task<int> AddAsync(Flight entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"INSERT INTO Flights (FlightNumber, OriginAirportId, DestinationAirportId, DepartureTime, ArrivalTime, 
                            AircraftId, Capacity, GateAgentId) VALUES (@FlightNumber, @OriginAirportId, @DestinationAirportId, 
                            @DepartureTime, @ArrivalTime, @AircraftId, @Capacity, @GateAgentId) RETURNING FlightId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> UpdateAsync(Flight entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = @"UPDATE Flights SET FlightNumber = @FlightNumber, OriginAirportId = @OriginAirportId, 
                            DestinationAirportId = @DestinationAirportId, DepartureTime = @DepartureTime, ArrivalTime = @ArrivalTime, 
                            AircraftId = @AircraftId, Capacity = @Capacity, GateAgentId = @GateAgentId WHERE FlightId = @FlightId RETURNING FlightId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        const string sql = "DELETE FROM Flights WHERE FlightId = @Id RETURNING FlightId";
        return await conn.QuerySingleAsync<int>(sql, new { Id = id });
    }
}

