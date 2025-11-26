using Dapper;
using ShopEase.API.Data;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;

namespace ShopEase.API.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly DapperContext _context;

    public ReviewRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Review?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT r.*, u.FirstName + ' ' + u.LastName as UserName
            FROM Reviews r
            INNER JOIN Users u ON r.UserId = u.Id
            WHERE r.Id = @Id";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Review>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId)
    {
        const string sql = @"
            SELECT r.*, u.FirstName + ' ' + u.LastName as UserName
            FROM Reviews r
            INNER JOIN Users u ON r.UserId = u.Id
            WHERE r.ProductId = @ProductId AND r.IsApproved = 1
            ORDER BY r.CreatedAt DESC";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Review>(sql, new { ProductId = productId });
    }

    public async Task<IEnumerable<Review>> GetByUserIdAsync(int userId)
    {
        const string sql = "SELECT * FROM Reviews WHERE UserId = @UserId ORDER BY CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Review>(sql, new { UserId = userId });
    }

    public async Task<int> CreateAsync(Review review)
    {
        const string sql = @"
            INSERT INTO Reviews (ProductId, UserId, Rating, Title, Comment, IsVerifiedPurchase, IsApproved, CreatedAt)
            VALUES (@ProductId, @UserId, @Rating, @Title, @Comment, @IsVerifiedPurchase, @IsApproved, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        review.CreatedAt = DateTime.UtcNow;
        using var connection = _context.CreateConnection();
        var id = await connection.ExecuteScalarAsync<int>(sql, review);

        // Update product rating
        await UpdateProductRatingAsync(review.ProductId);

        return id;
    }

    public async Task<bool> UpdateAsync(Review review)
    {
        const string sql = @"
            UPDATE Reviews 
            SET Rating = @Rating, Title = @Title, Comment = @Comment, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";
        
        review.UpdatedAt = DateTime.UtcNow;
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, review);

        if (affected > 0)
        {
            await UpdateProductRatingAsync(review.ProductId);
        }

        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var review = await GetByIdAsync(id);
        if (review == null) return false;

        const string sql = "DELETE FROM Reviews WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = id });

        if (affected > 0)
        {
            await UpdateProductRatingAsync(review.ProductId);
        }

        return affected > 0;
    }

    public async Task<bool> HasUserReviewedProductAsync(int userId, int productId)
    {
        const string sql = "SELECT COUNT(1) FROM Reviews WHERE UserId = @UserId AND ProductId = @ProductId";
        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { UserId = userId, ProductId = productId });
        return count > 0;
    }

    private async Task UpdateProductRatingAsync(int productId)
    {
        const string sql = @"
            UPDATE Products 
            SET Rating = ISNULL((SELECT AVG(CAST(Rating as DECIMAL(3,2))) FROM Reviews WHERE ProductId = @ProductId AND IsApproved = 1), 0),
                ReviewCount = (SELECT COUNT(*) FROM Reviews WHERE ProductId = @ProductId AND IsApproved = 1)
            WHERE Id = @ProductId";
        
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { ProductId = productId });
    }
}
