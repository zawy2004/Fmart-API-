using Fmart.Application.Common;
using Fmart.Application.DTOs.Review;
using Fmart.Application.Interfaces;
using Fmart.Domain.Entities;

namespace Fmart.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<List<ReviewDto>>> GetByProductAsync(int productId)
    {
        var reviews = await _unitOfWork.Reviews.GetByProductIdAsync(productId);
        var dtos = reviews.Select(MapToDto).ToList();
        return ApiResponse<List<ReviewDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<ReviewDto>> CreateAsync(int userId, CreateReviewDto dto)
    {
        if (await _unitOfWork.Reviews.HasUserReviewedAsync(userId, dto.ProductID))
            return ApiResponse<ReviewDto>.ErrorResponse("You have already reviewed this product.");

        var review = new Review
        {
            ProductID = dto.ProductID,
            UserID = userId,
            Rating = dto.Rating,
            ReviewTitle = dto.ReviewTitle,
            ReviewContent = dto.ReviewContent,
            IsVerifiedPurchase = false,
            IsApproved = false,
            CreatedDate = DateTime.UtcNow
        };

        // Check if user has purchased the product
        var orders = await _unitOfWork.Orders.GetByCustomerIdAsync(userId);
        review.IsVerifiedPurchase = orders.Any(o =>
            o.Status == Domain.Enums.OrderStatus.Completed &&
            o.OrderDetails.Any(d => d.ProductID == dto.ProductID));

        await _unitOfWork.Reviews.AddAsync(review);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<ReviewDto>.SuccessResponse(MapToDto(review), "Review submitted.");
    }

    public async Task<ApiResponse<string>> ApproveAsync(int reviewId, int approvedBy)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId);
        if (review == null)
            return ApiResponse<string>.ErrorResponse("Review not found.");

        review.IsApproved = true;
        review.ApprovedBy = approvedBy;
        review.ApprovedDate = DateTime.UtcNow;
        _unitOfWork.Reviews.Update(review);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Review approved.");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int reviewId)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId);
        if (review == null)
            return ApiResponse<string>.ErrorResponse("Review not found.");

        _unitOfWork.Reviews.Remove(review);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Review deleted.");
    }

    private static ReviewDto MapToDto(Review r) => new()
    {
        ReviewID = r.ReviewID,
        ProductID = r.ProductID,
        ProductName = r.Product?.ProductName ?? string.Empty,
        UserID = r.UserID,
        Username = r.User?.Username ?? string.Empty,
        Rating = r.Rating,
        ReviewTitle = r.ReviewTitle,
        ReviewContent = r.ReviewContent,
        IsVerifiedPurchase = r.IsVerifiedPurchase,
        IsApproved = r.IsApproved,
        CreatedDate = r.CreatedDate
    };
}
