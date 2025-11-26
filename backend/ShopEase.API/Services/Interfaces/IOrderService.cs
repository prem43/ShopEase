using ShopEase.API.DTOs;

namespace ShopEase.API.Services.Interfaces;

public interface IOrderService
{
    Task<OrderDTO?> GetByIdAsync(int id);
    Task<PagedResult<OrderDTO>> GetAllAsync(OrderFilterDTO filter);
    Task<PagedResult<OrderDTO>> GetByUserIdAsync(int userId, int page = 1, int pageSize = 10);
    Task<OrderDTO> CreateAsync(int userId, CreateOrderDTO dto);
    Task<bool> UpdateStatusAsync(int id, string status);
    Task<bool> CancelOrderAsync(int id, int userId);
    Task<DashboardStatsDTO> GetDashboardStatsAsync();
}
