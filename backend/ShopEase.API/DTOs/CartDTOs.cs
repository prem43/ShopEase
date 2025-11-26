using System.ComponentModel.DataAnnotations;

namespace ShopEase.API.DTOs;

public class CartDTO
{
    public int Id { get; set; }
    public List<CartItemDTO> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public int TotalItems { get; set; }
}

public class CartItemDTO
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int Stock { get; set; }
    public decimal Total { get; set; }
}

public class AddToCartDTO
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, 100)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDTO
{
    [Required]
    [Range(1, 100)]
    public int Quantity { get; set; }
}
