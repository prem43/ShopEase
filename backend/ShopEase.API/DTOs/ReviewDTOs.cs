using System.ComponentModel.DataAnnotations;

namespace ShopEase.API.DTOs;

public class ReviewDTO
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public bool IsVerifiedPurchase { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateReviewDTO
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Title { get; set; }
    public string? Comment { get; set; }
}

public class UpdateReviewDTO
{
    [Range(1, 5)]
    public int? Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
}
