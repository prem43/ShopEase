using Dapper;
using ShopEase.API.Data;
using ShopEase.API.DTOs;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;
using System.Text;

namespace ShopEase.API.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly DapperContext _context;

    public ProductRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT p.*, c.Name as CategoryName 
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            WHERE p.Id = @Id";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<Product?> GetBySlugAsync(string slug)
    {
        const string sql = @"
            SELECT p.*, c.Name as CategoryName 
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            WHERE p.Slug = @Slug";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { Slug = slug });
    }

    public async Task<PagedResult<Product>> GetAllAsync(ProductFilterDTO filter)
    {
        var sql = new StringBuilder(@"
            SELECT p.*, c.Name as CategoryName 
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            WHERE p.IsActive = 1");

        var countSql = new StringBuilder("SELECT COUNT(*) FROM Products p WHERE p.IsActive = 1");
        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(filter.Search))
        {
            sql.Append(" AND (p.Name LIKE @Search OR p.Description LIKE @Search)");
            countSql.Append(" AND (p.Name LIKE @Search OR p.Description LIKE @Search)");
            parameters.Add("Search", $"%{filter.Search}%");
        }

        if (filter.CategoryId.HasValue)
        {
            sql.Append(" AND p.CategoryId = @CategoryId");
            countSql.Append(" AND p.CategoryId = @CategoryId");
            parameters.Add("CategoryId", filter.CategoryId.Value);
        }

        if (filter.MinPrice.HasValue)
        {
            sql.Append(" AND p.Price >= @MinPrice");
            countSql.Append(" AND p.Price >= @MinPrice");
            parameters.Add("MinPrice", filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            sql.Append(" AND p.Price <= @MaxPrice");
            countSql.Append(" AND p.Price <= @MaxPrice");
            parameters.Add("MaxPrice", filter.MaxPrice.Value);
        }

        if (!string.IsNullOrEmpty(filter.Brand))
        {
            sql.Append(" AND p.Brand = @Brand");
            countSql.Append(" AND p.Brand = @Brand");
            parameters.Add("Brand", filter.Brand);
        }

        if (filter.InStock.HasValue && filter.InStock.Value)
        {
            sql.Append(" AND p.Stock > 0");
            countSql.Append(" AND p.Stock > 0");
        }

        if (filter.IsFeatured.HasValue)
        {
            sql.Append(" AND p.IsFeatured = @IsFeatured");
            countSql.Append(" AND p.IsFeatured = @IsFeatured");
            parameters.Add("IsFeatured", filter.IsFeatured.Value);
        }

        // Sorting
        var sortColumn = filter.SortBy?.ToLower() switch
        {
            "price" => "p.Price",
            "name" => "p.Name",
            "rating" => "p.Rating",
            "newest" => "p.CreatedAt",
            _ => "p.CreatedAt"
        };

        var sortOrder = filter.SortOrder?.ToLower() == "asc" ? "ASC" : "DESC";
        sql.Append($" ORDER BY {sortColumn} {sortOrder}");

        // Pagination
        var offset = (filter.Page - 1) * filter.PageSize;
        sql.Append(" OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY");
        parameters.Add("Offset", offset);
        parameters.Add("PageSize", filter.PageSize);

        using var connection = _context.CreateConnection();
        var items = await connection.QueryAsync<Product>(sql.ToString(), parameters);
        var totalCount = await connection.ExecuteScalarAsync<int>(countSql.ToString(), parameters);

        return new PagedResult<Product>
        {
            Items = items.ToList(),
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<IEnumerable<Product>> GetFeaturedAsync(int count = 8)
    {
        const string sql = @"
            SELECT TOP (@Count) p.*, c.Name as CategoryName 
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            WHERE p.IsActive = 1 AND p.IsFeatured = 1
            ORDER BY p.CreatedAt DESC";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Product>(sql, new { Count = count });
    }

    public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
    {
        const string sql = @"
            SELECT p.*, c.Name as CategoryName 
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            WHERE p.CategoryId = @CategoryId AND p.IsActive = 1
            ORDER BY p.CreatedAt DESC";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Product>(sql, new { CategoryId = categoryId });
    }

    public async Task<IEnumerable<Product>> GetRelatedAsync(int productId, int count = 4)
    {
        const string sql = @"
            SELECT TOP (@Count) p.*, c.Name as CategoryName 
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id
            WHERE p.CategoryId = (SELECT CategoryId FROM Products WHERE Id = @ProductId)
            AND p.Id != @ProductId AND p.IsActive = 1
            ORDER BY p.Rating DESC";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Product>(sql, new { ProductId = productId, Count = count });
    }

    public async Task<int> CreateAsync(Product product)
    {
        const string sql = @"
            INSERT INTO Products (Name, Slug, Description, Price, CompareAtPrice, Cost, SKU, Stock, 
                LowStockThreshold, CategoryId, Brand, Weight, Dimensions, ImageUrl, Images, 
                IsActive, IsFeatured, Rating, ReviewCount, CreatedAt)
            VALUES (@Name, @Slug, @Description, @Price, @CompareAtPrice, @Cost, @SKU, @Stock,
                @LowStockThreshold, @CategoryId, @Brand, @Weight, @Dimensions, @ImageUrl, @Images,
                @IsActive, @IsFeatured, @Rating, @ReviewCount, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        product.Slug = GenerateSlug(product.Name);
        product.CreatedAt = DateTime.UtcNow;
        
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, product);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        const string sql = @"
            UPDATE Products 
            SET Name = @Name, Slug = @Slug, Description = @Description, Price = @Price,
                CompareAtPrice = @CompareAtPrice, SKU = @SKU, Stock = @Stock, CategoryId = @CategoryId,
                Brand = @Brand, ImageUrl = @ImageUrl, Images = @Images, IsActive = @IsActive,
                IsFeatured = @IsFeatured, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";
        
        product.Slug = GenerateSlug(product.Name);
        product.UpdatedAt = DateTime.UtcNow;
        
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, product);
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "UPDATE Products SET IsActive = 0, UpdatedAt = @UpdatedAt WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = id, UpdatedAt = DateTime.UtcNow });
        return affected > 0;
    }

    public async Task<bool> UpdateStockAsync(int id, int quantity)
    {
        const string sql = "UPDATE Products SET Stock = Stock + @Quantity, UpdatedAt = @UpdatedAt WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = id, Quantity = quantity, UpdatedAt = DateTime.UtcNow });
        return affected > 0;
    }

    public async Task<int> GetTotalCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Products WHERE IsActive = 1";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<IEnumerable<string>> GetBrandsAsync()
    {
        const string sql = "SELECT DISTINCT Brand FROM Products WHERE Brand IS NOT NULL AND IsActive = 1 ORDER BY Brand";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<string>(sql);
    }

    private static string GenerateSlug(string name)
    {
        return name.ToLower()
            .Replace(" ", "-")
            .Replace("&", "and")
            .Replace("'", "")
            .Replace("\"", "");
    }
}
