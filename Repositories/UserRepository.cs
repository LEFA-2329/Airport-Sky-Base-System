using Dapper;
using Npgsql;
using SkyFlowAir.Interfaces;
using SkyFlowAir.Models;
using System.Data;

namespace SkyFlowAir.Repositories;

public class UserRepository : IDataRepository<User>
{
    private readonly string _connectionString = "Host=localhost;Database=skyflow_air;Username=postgres;Password=root";

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QueryAsync<User>("SELECT * FROM Users");
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QuerySingleOrDefaultAsync<User>("SELECT * FROM Users WHERE UserId = @Id", new { Id = id });
    }

    public async Task<int> AddAsync(User entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"INSERT INTO Users (Username, PasswordHash, Role, Email, FirstName, LastName) 
                    VALUES (@Username, @PasswordHash, @Role, @Email, @FirstName, @LastName) RETURNING UserId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> UpdateAsync(User entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"UPDATE Users SET Username = @Username, PasswordHash = @PasswordHash, Role = @Role, 
                    Email = @Email, FirstName = @FirstName, LastName = @LastName WHERE UserId = @UserId RETURNING UserId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = "DELETE FROM Users WHERE UserId = @Id RETURNING UserId";
        return await conn.QuerySingleAsync<int>(sql, new { Id = id });
    }

    public async Task<User?> AuthenticateAsync(string username, string passwordHash)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = "SELECT * FROM Users WHERE Username = @Username";
        var user = await conn.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });
        if (user != null && BCrypt.Net.BCrypt.Verify(passwordHash, user.PasswordHash))
        {
            return user;
        }
        return null;
    }
}

