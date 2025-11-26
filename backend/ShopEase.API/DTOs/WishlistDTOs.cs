namespace ShopEase.API.DTOs;

public class WishlistItemDTO
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool InStock { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AddToWishlistDTO
{
    public int ProductId { get; set; }
}
