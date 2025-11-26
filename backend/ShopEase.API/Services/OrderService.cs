using ShopEase.API.DTOs;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;
using ShopEase.API.Services.Interfaces;

namespace ShopEase.API.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUserRepository userRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
    }

    public async Task<OrderDTO?> GetByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        return order != null ? MapToDTO(order) : null;
    }

    public async Task<PagedResult<OrderDTO>> GetAllAsync(OrderFilterDTO filter)
    {
        var result = await _orderRepository.GetAllAsync(filter);
        return new PagedResult<OrderDTO>
        {
            Items = result.Items.Select(MapToDTO).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<PagedResult<OrderDTO>> GetByUserIdAsync(int userId, int page = 1, int pageSize = 10)
    {
        var result = await _orderRepository.GetByUserIdAsync(userId, page, pageSize);
        return new PagedResult<OrderDTO>
        {
            Items = result.Items.Select(MapToDTO).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<OrderDTO> CreateAsync(int userId, CreateOrderDTO dto)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null || !cart.Items.Any())
            throw new InvalidOperationException("Cart is empty");

        // Calculate totals
        var subtotal = cart.Items.Sum(i => i.Price * i.Quantity);
        var tax = subtotal * 0.08m; // 8% tax
        var shippingCost = subtotal >= 100 ? 0 : 9.99m; // Free shipping over $100
        var totalAmount = subtotal + tax + shippingCost;

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            UserId = userId,
            Status = "Pending",
            PaymentStatus = "Pending",
            PaymentMethod = dto.PaymentMethod,
            Subtotal = subtotal,
            Tax = tax,
            ShippingCost = shippingCost,
            TotalAmount = totalAmount,
            CouponCode = dto.CouponCode,
            ShippingAddress = dto.ShippingAddress,
            ShippingCity = dto.ShippingCity,
            ShippingState = dto.ShippingState,
            ShippingZipCode = dto.ShippingZipCode,
            ShippingCountry = dto.ShippingCountry,
            Notes = dto.Notes
        };

        var orderId = await _orderRepository.CreateAsync(order);
        order.Id = orderId;

        // Add order items and update stock
        foreach (var item in cart.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null) continue;

            var orderItem = new OrderItem
            {
                OrderId = orderId,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                SKU = product.SKU,
                Quantity = item.Quantity,
                UnitPrice = item.Price,
                TotalPrice = item.Price * item.Quantity
            };

            await _orderRepository.AddOrderItemAsync(orderItem);
            await _productRepository.UpdateStockAsync(item.ProductId, -item.Quantity);
        }

        // Clear cart after order
        await _cartRepository.ClearCartAsync(cart.Id);

        // Mark as paid (for demo purposes)
        await _orderRepository.UpdatePaymentStatusAsync(orderId, "Paid");
        await _orderRepository.UpdateStatusAsync(orderId, "Processing");

        return await GetByIdAsync(orderId) ?? throw new InvalidOperationException("Failed to create order");
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        return await _orderRepository.UpdateStatusAsync(id, status);
    }

    public async Task<bool> CancelOrderAsync(int id, int userId)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null || order.UserId != userId)
            return false;

        if (order.Status != "Pending" && order.Status != "Processing")
            return false;

        // Restore stock
        foreach (var item in order.Items)
        {
            await _productRepository.UpdateStockAsync(item.ProductId, item.Quantity);
        }

        return await _orderRepository.UpdateStatusAsync(id, "Cancelled");
    }

    public async Task<DashboardStatsDTO> GetDashboardStatsAsync()
    {
        var totalRevenue = await _orderRepository.GetTotalRevenueAsync();
        var totalOrders = await _orderRepository.GetTotalCountAsync();
        var totalProducts = await _productRepository.GetTotalCountAsync();
        var totalCustomers = await _userRepository.GetTotalCountAsync();
        var recentOrders = await _orderRepository.GetRecentOrdersAsync(5);

        return new DashboardStatsDTO
        {
            TotalRevenue = totalRevenue,
            TotalOrders = totalOrders,
            TotalProducts = totalProducts,
            TotalCustomers = totalCustomers,
            RevenueGrowth = 12.5m, // Mock data
            OrdersGrowth = 8.2m,   // Mock data
            RecentOrders = recentOrders.Select(o => new RecentOrderDTO
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerName = o.UserName ?? "Unknown",
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                CreatedAt = o.CreatedAt
            }).ToList()
        };
    }

    private static string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
    }

    private static OrderDTO MapToDTO(Order order)
    {
        return new OrderDTO
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status,
            PaymentStatus = order.PaymentStatus,
            PaymentMethod = order.PaymentMethod,
            Subtotal = order.Subtotal,
            Tax = order.Tax,
            ShippingCost = order.ShippingCost,
            Discount = order.Discount,
            TotalAmount = order.TotalAmount,
            ShippingAddress = new ShippingAddressDTO
            {
                Street = order.ShippingAddress,
                City = order.ShippingCity,
                State = order.ShippingState,
                ZipCode = order.ShippingZipCode,
                Country = order.ShippingCountry
            },
            Items = order.Items.Select(i => new OrderItemDTO
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                ProductImage = i.ProductImage,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList(),
            CreatedAt = order.CreatedAt,
            ShippedAt = order.ShippedAt,
            DeliveredAt = order.DeliveredAt
        };
    }
}
