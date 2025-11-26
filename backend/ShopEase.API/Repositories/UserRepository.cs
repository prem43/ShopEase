using Dapper;
using ShopEase.API.Data;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;

namespace ShopEase.API.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DapperContext _context;

    public UserRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Users WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = "SELECT * FROM Users WHERE Email = @Email";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Users ORDER BY CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<User>(sql);
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql = @"
            INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Phone, Role, IsActive, CreatedAt)
            VALUES (@Email, @PasswordHash, @FirstName, @LastName, @Phone, @Role, @IsActive, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, user);
    }

    public async Task<bool> UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE Users 
            SET FirstName = @FirstName, LastName = @LastName, Phone = @Phone, 
                IsActive = @IsActive, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";
        
        user.UpdatedAt = DateTime.UtcNow;
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, user);
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Users WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        const string sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email";

        try
        {
            using var connection = _context.CreateConnection();

            // Cast to SqlConnection so we can use OpenAsync()
            if (connection is Microsoft.Data.SqlClient.SqlConnection sqlConn)
            {
                await sqlConn.OpenAsync();
            }
            else
            {
                connection.Open(); // fallback
            }

            var count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });
            return count > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("DB error in EmailExistsAsync: " + ex.Message);
            Console.WriteLine(ex);
            throw;
        }
    }


    public async Task<int> GetTotalCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Users WHERE Role = 'Customer'";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }
}
