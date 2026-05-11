using Fmart.Application.Common;
using Fmart.Application.DTOs.Promotion;
using Fmart.Application.DTOs.Coupon;
using Fmart.Application.Interfaces;
using Fmart.Domain.Entities;

namespace Fmart.Application.Services;

public class PromotionService : IPromotionService
{
    private readonly IUnitOfWork _unitOfWork;

    public PromotionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<List<PromotionDto>>> GetActiveAsync()
    {
        var promotions = await _unitOfWork.Promotions.GetActivePromotionsAsync();
        var dtos = promotions.Select(p => new PromotionDto
        {
            PromotionID = p.PromotionID,
            PromotionName = p.PromotionName,
            Description = p.Description,
            PromotionType = p.PromotionType.ToString(),
            DiscountValue = p.DiscountValue,
            MinOrderAmount = p.MinOrderAmount,
            MaxDiscountAmount = p.MaxDiscountAmount,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            UsageLimit = p.UsageLimit,
            UsageCount = p.UsageCount,
            IsActive = p.IsActive
        }).ToList();

        return ApiResponse<List<PromotionDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<PromotionDto>> CreateAsync(CreatePromotionDto dto, int createdBy)
    {
        var promotion = new Promotion
        {
            PromotionName = dto.PromotionName,
            Description = dto.Description,
            PromotionType = dto.PromotionType,
            DiscountValue = dto.DiscountValue,
            MinOrderAmount = dto.MinOrderAmount,
            MaxDiscountAmount = dto.MaxDiscountAmount,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            UsageLimit = dto.UsageLimit,
            IsActive = true,
            CreatedBy = createdBy,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.Promotions.AddAsync(promotion);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<PromotionDto>.SuccessResponse(new PromotionDto
        {
            PromotionID = promotion.PromotionID,
            PromotionName = promotion.PromotionName,
            PromotionType = promotion.PromotionType.ToString(),
            DiscountValue = promotion.DiscountValue,
            StartDate = promotion.StartDate,
            EndDate = promotion.EndDate,
            IsActive = promotion.IsActive
        }, "Promotion created.");
    }

    public async Task<ApiResponse<string>> DeactivateAsync(int promotionId)
    {
        var promotion = await _unitOfWork.Promotions.GetByIdAsync(promotionId);
        if (promotion == null)
            return ApiResponse<string>.ErrorResponse("Promotion not found.");

        promotion.IsActive = false;
        _unitOfWork.Promotions.Update(promotion);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Promotion deactivated.");
    }
}

public class CouponService : ICouponService
{
    private readonly IUnitOfWork _unitOfWork;

    public CouponService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<CouponDto>> GetByCodeAsync(string code)
    {
        var coupon = await _unitOfWork.Coupons.GetByCodeAsync(code);
        if (coupon == null)
            return ApiResponse<CouponDto>.ErrorResponse("Coupon not found.");

        return ApiResponse<CouponDto>.SuccessResponse(MapToDto(coupon));
    }

    public async Task<ApiResponse<CouponDto>> CreateAsync(CreateCouponDto dto, int createdBy)
    {
        var existing = await _unitOfWork.Coupons.GetByCodeAsync(dto.CouponCode);
        if (existing != null)
            return ApiResponse<CouponDto>.ErrorResponse("Coupon code already exists.");

        var coupon = new Coupon
        {
            CouponCode = dto.CouponCode,
            CouponName = dto.CouponName,
            Description = dto.Description,
            DiscountType = dto.DiscountType,
            DiscountValue = dto.DiscountValue,
            MinOrderAmount = dto.MinOrderAmount,
            MaxDiscountAmount = dto.MaxDiscountAmount,
            UsageLimit = dto.UsageLimit,
            UserLimit = dto.UserLimit,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            IsActive = true,
            CreatedBy = createdBy,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.Coupons.AddAsync(coupon);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<CouponDto>.SuccessResponse(MapToDto(coupon), "Coupon created.");
    }

    public async Task<ApiResponse<List<CouponDto>>> GetAllAsync()
    {
        var coupons = await _unitOfWork.Coupons.GetAllAsync();
        return ApiResponse<List<CouponDto>>.SuccessResponse(coupons.Select(MapToDto).ToList());
    }

    public async Task<ApiResponse<string>> DeactivateAsync(int couponId)
    {
        var coupon = await _unitOfWork.Coupons.GetByIdAsync(couponId);
        if (coupon == null)
            return ApiResponse<string>.ErrorResponse("Coupon not found.");

        coupon.IsActive = false;
        _unitOfWork.Coupons.Update(coupon);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Coupon deactivated.");
    }

    private static CouponDto MapToDto(Coupon c) => new()
    {
        CouponID = c.CouponID,
        CouponCode = c.CouponCode,
        CouponName = c.CouponName,
        Description = c.Description,
        DiscountType = c.DiscountType.ToString(),
        DiscountValue = c.DiscountValue,
        MinOrderAmount = c.MinOrderAmount,
        MaxDiscountAmount = c.MaxDiscountAmount,
        UsageLimit = c.UsageLimit,
        UsageCount = c.UsageCount,
        StartDate = c.StartDate,
        EndDate = c.EndDate,
        IsActive = c.IsActive
    };
}
