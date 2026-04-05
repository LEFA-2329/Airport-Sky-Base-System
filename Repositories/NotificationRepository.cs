using Dapper;
using Npgsql;
using SkyFlowAir.Interfaces;
using SkyFlowAir.Models;
using System.Data;
using System.Collections.Generic;

namespace SkyFlowAir.Repositories;

public class NotificationRepository : IDataRepository<Notification>
{
    private readonly string _connectionString = "Host=localhost;Database=skyflow_air;Username=postgres;Password=root";

    public async Task<IEnumerable<Notification>> GetAllAsync()
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QueryAsync<Notification>("SELECT * FROM Notifications ORDER BY CreatedAt DESC");
    }

    public async Task<Notification?> GetByIdAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QuerySingleOrDefaultAsync<Notification>("SELECT * FROM Notifications WHERE NotificationId = @Id", new { Id = id });
    }

    public async Task<int> AddAsync(Notification entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"INSERT INTO Notifications (UserId, Message) VALUES (@UserId, @Message) RETURNING NotificationId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> UpdateAsync(Notification entity)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = @"UPDATE Notifications SET IsRead = @IsRead WHERE NotificationId = @NotificationId RETURNING NotificationId";
        return await conn.QuerySingleAsync<int>(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        var sql = "DELETE FROM Notifications WHERE NotificationId = @Id RETURNING NotificationId";
        return await conn.QuerySingleAsync<int>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Notification>> GetByUserIdAsync(int userId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        return await conn.QueryAsync<Notification>("SELECT * FROM Notifications WHERE UserId = @UserId ORDER BY CreatedAt DESC", new { UserId = userId });
    }

    public async Task MarkAsReadAsync(int notificationId)
    {
        using IDbConnection conn = new NpgsqlConnection(_connectionString);
        await conn.ExecuteAsync("UPDATE Notifications SET IsRead = true WHERE NotificationId = @Id", new { Id = notificationId });
    }
}

