using System.ComponentModel.DataAnnotations;
using Fmart.Domain.Enums;

namespace Fmart.Application.DTOs.Promotion;

public class PromotionDto
{
    public int PromotionID { get; set; }
    public string PromotionName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string PromotionType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? UsageLimit { get; set; }
    public int UsageCount { get; set; }
    public bool IsActive { get; set; }
}

public class CreatePromotionDto
{
    [Required, MaxLength(200)]
    public string PromotionName { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required]
    public PromotionType PromotionType { get; set; }
    [Range(0, double.MaxValue)]
    public decimal DiscountValue { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
    public int? UsageLimit { get; set; }
    public List<int>? ProductIDs { get; set; }
    public List<int>? CategoryIDs { get; set; }
}
