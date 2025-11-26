namespace ShopEase.API.DTOs;

public class DashboardStatsDTO
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public decimal RevenueGrowth { get; set; }
    public decimal OrdersGrowth { get; set; }
    public List<RecentOrderDTO> RecentOrders { get; set; } = new();
    public List<TopProductDTO> TopProducts { get; set; } = new();
    public List<SalesChartDTO> SalesChart { get; set; } = new();
}

public class RecentOrderDTO
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class TopProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int TotalSold { get; set; }
    public decimal Revenue { get; set; }
}

public class SalesChartDTO
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}
