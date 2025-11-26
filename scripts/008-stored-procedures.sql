-- Create Stored Procedures for E-Commerce Operations
USE ShopEaseDB;
GO

-- Get Products with Filtering and Pagination
CREATE OR ALTER PROCEDURE sp_GetProducts
    @CategoryId INT = NULL,
    @Search NVARCHAR(255) = NULL,
    @MinPrice DECIMAL(18,2) = NULL,
    @MaxPrice DECIMAL(18,2) = NULL,
    @SortBy NVARCHAR(50) = 'newest',
    @Page INT = 1,
    @PageSize INT = 12
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Offset INT = (@Page - 1) * @PageSize;
    
    SELECT 
        p.Id,
        p.Name,
        p.Description,
        p.Price,
        p.OriginalPrice,
        p.Stock,
        p.ImageUrl,
        p.CategoryId,
        c.Name AS CategoryName,
        p.Rating,
        p.ReviewCount,
        p.IsFeatured,
        p.CreatedAt,
        COUNT(*) OVER() AS TotalCount
    FROM Products p
    INNER JOIN Categories c ON p.CategoryId = c.Id
    WHERE p.IsActive = 1
        AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
        AND (@Search IS NULL OR p.Name LIKE '%' + @Search + '%' OR p.Description LIKE '%' + @Search + '%')
        AND (@MinPrice IS NULL OR p.Price >= @MinPrice)
        AND (@MaxPrice IS NULL OR p.Price <= @MaxPrice)
    ORDER BY 
        CASE WHEN @SortBy = 'newest' THEN p.CreatedAt END DESC,
        CASE WHEN @SortBy = 'price-asc' THEN p.Price END ASC,
        CASE WHEN @SortBy = 'price-desc' THEN p.Price END DESC,
        CASE WHEN @SortBy = 'rating' THEN p.Rating END DESC,
        CASE WHEN @SortBy = 'popular' THEN p.ReviewCount END DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- Get Featured Products
CREATE OR ALTER PROCEDURE sp_GetFeaturedProducts
    @Limit INT = 8
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@Limit)
        p.Id,
        p.Name,
        p.Description,
        p.Price,
        p.OriginalPrice,
        p.Stock,
        p.ImageUrl,
        p.CategoryId,
        c.Name AS CategoryName,
        p.Rating,
        p.ReviewCount,
        p.IsFeatured,
        p.CreatedAt
    FROM Products p
    INNER JOIN Categories c ON p.CategoryId = c.Id
    WHERE p.IsActive = 1 AND p.IsFeatured = 1
    ORDER BY p.Rating DESC, p.ReviewCount DESC;
END
GO

-- Get Categories with Product Count
CREATE OR ALTER PROCEDURE sp_GetCategories
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c.Id,
        c.Name,
        c.Description,
        c.ImageUrl,
        COUNT(p.Id) AS ProductCount
    FROM Categories c
    LEFT JOIN Products p ON c.Id = p.CategoryId AND p.IsActive = 1
    WHERE c.IsActive = 1
    GROUP BY c.Id, c.Name, c.Description, c.ImageUrl, c.SortOrder
    ORDER BY c.SortOrder;
END
GO

-- Create Order
CREATE OR ALTER PROCEDURE sp_CreateOrder
    @UserId INT,
    @PaymentMethod NVARCHAR(50),
    @ShippingFirstName NVARCHAR(100),
    @ShippingLastName NVARCHAR(100),
    @ShippingAddress1 NVARCHAR(255),
    @ShippingAddress2 NVARCHAR(255) = NULL,
    @ShippingCity NVARCHAR(100),
    @ShippingState NVARCHAR(100),
    @ShippingZipCode NVARCHAR(20),
    @ShippingCountry NVARCHAR(100),
    @ShippingPhone NVARCHAR(20),
    @BillingFirstName NVARCHAR(100),
    @BillingLastName NVARCHAR(100),
    @BillingAddress1 NVARCHAR(255),
    @BillingAddress2 NVARCHAR(255) = NULL,
    @BillingCity NVARCHAR(100),
    @BillingState NVARCHAR(100),
    @BillingZipCode NVARCHAR(20),
    @BillingCountry NVARCHAR(100),
    @BillingPhone NVARCHAR(20),
    @OrderId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Calculate totals from cart
        DECLARE @Subtotal DECIMAL(18,2);
        DECLARE @Tax DECIMAL(18,2);
        DECLARE @Shipping DECIMAL(18,2);
        DECLARE @Total DECIMAL(18,2);
        DECLARE @OrderNumber NVARCHAR(50);
        
        SELECT @Subtotal = SUM(p.Price * ci.Quantity)
        FROM CartItems ci
        INNER JOIN Products p ON ci.ProductId = p.Id
        WHERE ci.UserId = @UserId;
        
        SET @Tax = @Subtotal * 0.08;
        SET @Shipping = CASE WHEN @Subtotal >= 50 THEN 0 ELSE 9.99 END;
        SET @Total = @Subtotal + @Tax + @Shipping;
        SET @OrderNumber = 'ORD-' + FORMAT(GETUTCDATE(), 'yyyy') + '-' + RIGHT('0000' + CAST((SELECT ISNULL(MAX(Id), 0) + 1 FROM Orders) AS NVARCHAR), 4);
        
        -- Create order
        INSERT INTO Orders (OrderNumber, UserId, Status, Subtotal, Tax, Shipping, Discount, Total, PaymentMethod, PaymentStatus,
            ShippingFirstName, ShippingLastName, ShippingAddress1, ShippingAddress2, ShippingCity, ShippingState, ShippingZipCode, ShippingCountry, ShippingPhone,
            BillingFirstName, BillingLastName, BillingAddress1, BillingAddress2, BillingCity, BillingState, BillingZipCode, BillingCountry, BillingPhone)
        VALUES (@OrderNumber, @UserId, 'Pending', @Subtotal, @Tax, @Shipping, 0, @Total, @PaymentMethod, 'Pending',
            @ShippingFirstName, @ShippingLastName, @ShippingAddress1, @ShippingAddress2, @ShippingCity, @ShippingState, @ShippingZipCode, @ShippingCountry, @ShippingPhone,
            @BillingFirstName, @BillingLastName, @BillingAddress1, @BillingAddress2, @BillingCity, @BillingState, @BillingZipCode, @BillingCountry, @BillingPhone);
        
        SET @OrderId = SCOPE_IDENTITY();
        
        -- Create order items from cart
        INSERT INTO OrderItems (OrderId, ProductId, ProductName, ProductSKU, Price, Quantity, ImageUrl)
        SELECT @OrderId, p.Id, p.Name, p.SKU, p.Price, ci.Quantity, p.ImageUrl
        FROM CartItems ci
        INNER JOIN Products p ON ci.ProductId = p.Id
        WHERE ci.UserId = @UserId;
        
        -- Update product stock
        UPDATE p
        SET p.Stock = p.Stock - ci.Quantity
        FROM Products p
        INNER JOIN CartItems ci ON p.Id = ci.ProductId
        WHERE ci.UserId = @UserId;
        
        -- Clear cart
        DELETE FROM CartItems WHERE UserId = @UserId;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Get User Orders
CREATE OR ALTER PROCEDURE sp_GetUserOrders
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        o.Id,
        o.OrderNumber,
        o.Status,
        o.Subtotal,
        o.Tax,
        o.Shipping,
        o.Discount,
        o.Total,
        o.PaymentMethod,
        o.PaymentStatus,
        o.CreatedAt,
        (SELECT COUNT(*) FROM OrderItems WHERE OrderId = o.Id) AS ItemCount
    FROM Orders o
    WHERE o.UserId = @UserId
    ORDER BY o.CreatedAt DESC;
END
GO

PRINT 'Stored procedures created successfully!';
