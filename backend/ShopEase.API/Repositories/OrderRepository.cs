using Dapper;
using ShopEase.API.Data;
using ShopEase.API.DTOs;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;

namespace ShopEase.API.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly DapperContext _context;

    public OrderRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        const string orderSql = @"
            SELECT o.*, u.FirstName + ' ' + u.LastName as UserName, u.Email as UserEmail
            FROM Orders o
            INNER JOIN Users u ON o.UserId = u.Id
            WHERE o.Id = @Id";
        
        const string itemsSql = @"
            SELECT oi.*, p.ImageUrl as ProductImage
            FROM OrderItems oi
            LEFT JOIN Products p ON oi.ProductId = p.Id
            WHERE oi.OrderId = @OrderId";
        
        using var connection = _context.CreateConnection();
        var order = await connection.QueryFirstOrDefaultAsync<Order>(orderSql, new { Id = id });
        
        if (order != null)
        {
            var items = await connection.QueryAsync<OrderItem>(itemsSql, new { OrderId = order.Id });
            order.Items = items.ToList();
        }

        return order;
    }

    public async Task<Order?> GetByOrderNumberAsync(string orderNumber)
    {
        const string sql = "SELECT * FROM Orders WHERE OrderNumber = @OrderNumber";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Order>(sql, new { OrderNumber = orderNumber });
    }

    public async Task<PagedResult<Order>> GetAllAsync(OrderFilterDTO filter)
    {
        var sql = @"
            SELECT o.*, u.FirstName + ' ' + u.LastName as UserName, u.Email as UserEmail
            FROM Orders o
            INNER JOIN Users u ON o.UserId = u.Id
            WHERE 1=1";

        var countSql = "SELECT COUNT(*) FROM Orders o WHERE 1=1";
        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(filter.Status))
        {
            sql += " AND o.Status = @Status";
            countSql += " AND o.Status = @Status";
            parameters.Add("Status", filter.Status);
        }

        if (!string.IsNullOrEmpty(filter.PaymentStatus))
        {
            sql += " AND o.PaymentStatus = @PaymentStatus";
            countSql += " AND o.PaymentStatus = @PaymentStatus";
            parameters.Add("PaymentStatus", filter.PaymentStatus);
        }

        if (filter.FromDate.HasValue)
        {
            sql += " AND o.CreatedAt >= @FromDate";
            countSql += " AND o.CreatedAt >= @FromDate";
            parameters.Add("FromDate", filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            sql += " AND o.CreatedAt <= @ToDate";
            countSql += " AND o.CreatedAt <= @ToDate";
            parameters.Add("ToDate", filter.ToDate.Value);
        }

        sql += " ORDER BY o.CreatedAt DESC OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
        parameters.Add("Offset", (filter.Page - 1) * filter.PageSize);
        parameters.Add("PageSize", filter.PageSize);

        using var connection = _context.CreateConnection();
        var orders = await connection.QueryAsync<Order>(sql, parameters);
        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

        return new PagedResult<Order>
        {
            Items = orders.ToList(),
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<PagedResult<Order>> GetByUserIdAsync(int userId, int page, int pageSize)
    {
        const string sql = @"
            SELECT * FROM Orders 
            WHERE UserId = @UserId 
            ORDER BY CreatedAt DESC 
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
        
        const string countSql = "SELECT COUNT(*) FROM Orders WHERE UserId = @UserId";

        using var connection = _context.CreateConnection();
        var orders = await connection.QueryAsync<Order>(sql, new { UserId = userId, Offset = (page - 1) * pageSize, PageSize = pageSize });
        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, new { UserId = userId });

        // Get items for each order
        foreach (var order in orders)
        {
            const string itemsSql = @"
                SELECT oi.*, p.ImageUrl as ProductImage
                FROM OrderItems oi
                LEFT JOIN Products p ON oi.ProductId = p.Id
                WHERE oi.OrderId = @OrderId";
            
            var items = await connection.QueryAsync<OrderItem>(itemsSql, new { OrderId = order.Id });
            order.Items = items.ToList();
        }

        return new PagedResult<Order>
        {
            Items = orders.ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<int> CreateAsync(Order order)
    {
        const string sql = @"
            INSERT INTO Orders (OrderNumber, UserId, Status, PaymentStatus, PaymentMethod, Subtotal, Tax, 
                ShippingCost, Discount, TotalAmount, CouponCode, ShippingAddress, ShippingCity, 
                ShippingState, ShippingZipCode, ShippingCountry, Notes, CreatedAt)
            VALUES (@OrderNumber, @UserId, @Status, @PaymentStatus, @PaymentMethod, @Subtotal, @Tax,
                @ShippingCost, @Discount, @TotalAmount, @CouponCode, @ShippingAddress, @ShippingCity,
                @ShippingState, @ShippingZipCode, @ShippingCountry, @Notes, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        order.CreatedAt = DateTime.UtcNow;
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, order);
    }

    public async Task<int> AddOrderItemAsync(OrderItem item)
    {
        const string sql = @"
            INSERT INTO OrderItems (OrderId, ProductId, ProductName, SKU, Quantity, UnitPrice, TotalPrice)
            VALUES (@OrderId, @ProductId, @ProductName, @SKU, @Quantity, @UnitPrice, @TotalPrice);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var sql = "UPDATE Orders SET Status = @Status, UpdatedAt = @UpdatedAt";
        
        if (status == "Shipped")
            sql += ", ShippedAt = @UpdatedAt";
        else if (status == "Delivered")
            sql += ", DeliveredAt = @UpdatedAt";
        
        sql += " WHERE Id = @Id";

        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = id, Status = status, UpdatedAt = DateTime.UtcNow });
        return affected > 0;
    }

    public async Task<bool> UpdatePaymentStatusAsync(int id, string paymentStatus)
    {
        const string sql = "UPDATE Orders SET PaymentStatus = @PaymentStatus, UpdatedAt = @UpdatedAt WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = id, PaymentStatus = paymentStatus, UpdatedAt = DateTime.UtcNow });
        return affected > 0;
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        const string sql = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders WHERE PaymentStatus = 'Paid'";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<decimal>(sql);
    }

    public async Task<int> GetTotalCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Orders";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<IEnumerable<Order>> GetRecentOrdersAsync(int count = 10)
    {
        const string sql = @"
            SELECT TOP (@Count) o.*, u.FirstName + ' ' + u.LastName as UserName
            FROM Orders o
            INNER JOIN Users u ON o.UserId = u.Id
            ORDER BY o.CreatedAt DESC";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Order>(sql, new { Count = count });
    }
}
