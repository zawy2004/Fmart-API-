using System.ComponentModel.DataAnnotations;

namespace Fmart.Application.DTOs.Review;

public class ReviewDto
{
    public int ReviewID { get; set; }
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? ReviewTitle { get; set; }
    public string? ReviewContent { get; set; }
    public bool IsVerifiedPurchase { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class CreateReviewDto
{
    [Required]
    public int ProductID { get; set; }
    [Range(1, 5)]
    public int Rating { get; set; }
    [MaxLength(200)]
    public string? ReviewTitle { get; set; }
    [MaxLength(2000)]
    public string? ReviewContent { get; set; }
}
