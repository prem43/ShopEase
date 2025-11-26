using ShopEase.API.DTOs;
using ShopEase.API.Models;

namespace ShopEase.API.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<Order?> GetByOrderNumberAsync(string orderNumber);
    Task<PagedResult<Order>> GetAllAsync(OrderFilterDTO filter);
    Task<PagedResult<Order>> GetByUserIdAsync(int userId, int page, int pageSize);
    Task<int> CreateAsync(Order order);
    Task<int> AddOrderItemAsync(OrderItem item);
    Task<bool> UpdateStatusAsync(int id, string status);
    Task<bool> UpdatePaymentStatusAsync(int id, string paymentStatus);
    Task<decimal> GetTotalRevenueAsync();
    Task<int> GetTotalCountAsync();
    Task<IEnumerable<Order>> GetRecentOrdersAsync(int count = 10);
}
