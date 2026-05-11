using Fmart.Application.Common;
using Fmart.Application.DTOs.Review;

namespace Fmart.Application.Interfaces;

public interface IReviewService
{
    Task<ApiResponse<List<ReviewDto>>> GetByProductAsync(int productId);
    Task<ApiResponse<ReviewDto>> CreateAsync(int userId, CreateReviewDto dto);
    Task<ApiResponse<string>> ApproveAsync(int reviewId, int approvedBy);
    Task<ApiResponse<string>> DeleteAsync(int reviewId);
}
