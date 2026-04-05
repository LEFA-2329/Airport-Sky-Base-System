using Dapper;
using Npgsql;
using SkyFlowAir.Interfaces;
using SkyFlowAir.Models;
using System.Data;

namespace SkyFlowAir.Repositories;

public class PassengerRepository : IDataRepository<Passenger>
{
    private readonly string _connectionString = "Host=localhost;Database=skyflow_air;Username=postgres;Password=root";

    public async Task<IEnumerable<Passenger>> GetAllAsync()
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QueryAsync<Passenger>("SELECT * FROM Passengers");
    }

    public async Task<Passenger?> GetByIdAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QuerySingleOrDefaultAsync<Passenger>("SELECT * FROM Passengers WHERE PassengerId = @Id", new { Id = id });
    }

    public async Task<int> AddAsync(Passenger entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"INSERT INTO Passengers (UserId, PassportNumber, DateOfBirth, Nationality, ContactNumber) 
                    VALUES (@UserId, @PassportNumber, @DateOfBirth, @Nationality, @ContactNumber) RETURNING PassengerId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> UpdateAsync(Passenger entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"UPDATE Passengers SET UserId = @UserId, PassportNumber = @PassportNumber, 
                    DateOfBirth = @DateOfBirth, Nationality = @Nationality, ContactNumber = @ContactNumber 
                    WHERE PassengerId = @PassengerId RETURNING PassengerId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = "DELETE FROM Passengers WHERE PassengerId = @Id RETURNING PassengerId";
        return await conn.QuerySingleAsync<int>(sql, new { Id = id });
    }

    public async Task<Passenger?> GetByPassportAsync(string passportNumber)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QuerySingleOrDefaultAsync<Passenger>("SELECT * FROM Passengers WHERE PassportNumber = @PassportNumber", new { PassportNumber = passportNumber });
    }

    public async Task<IEnumerable<Passenger>> GetByFlightIdAsync(int flightId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"SELECT p.* FROM Passengers p 
                    INNER JOIN Bookings b ON p.PassengerId = b.PassengerId 
                    WHERE b.FlightId = @FlightId";
        return await conn.QueryAsync<Passenger>(sql, new { FlightId = flightId });
    }
}

