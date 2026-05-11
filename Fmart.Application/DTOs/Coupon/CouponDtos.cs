using System.ComponentModel.DataAnnotations;
using Fmart.Domain.Enums;

namespace Fmart.Application.DTOs.Coupon;

public class CouponDto
{
    public int CouponID { get; set; }
    public string CouponCode { get; set; } = string.Empty;
    public string CouponName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int? UsageLimit { get; set; }
    public int UsageCount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
}

public class CreateCouponDto
{
    [Required, MaxLength(50)]
    public string CouponCode { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string CouponName { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required]
    public DiscountType DiscountType { get; set; }
    [Range(0, double.MaxValue)]
    public decimal DiscountValue { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int? UsageLimit { get; set; }
    public int? UserLimit { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
}
