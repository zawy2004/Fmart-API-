using Fmart.Application.Common;
using Fmart.Application.DTOs.Promotion;
using Fmart.Application.DTOs.Coupon;

namespace Fmart.Application.Interfaces;

public interface IPromotionService
{
    Task<ApiResponse<List<PromotionDto>>> GetActiveAsync();
    Task<ApiResponse<PromotionDto>> CreateAsync(CreatePromotionDto dto, int createdBy);
    Task<ApiResponse<string>> DeactivateAsync(int promotionId);
}

public interface ICouponService
{
    Task<ApiResponse<CouponDto>> GetByCodeAsync(string code);
    Task<ApiResponse<CouponDto>> CreateAsync(CreateCouponDto dto, int createdBy);
    Task<ApiResponse<List<CouponDto>>> GetAllAsync();
    Task<ApiResponse<string>> DeactivateAsync(int couponId);
}
