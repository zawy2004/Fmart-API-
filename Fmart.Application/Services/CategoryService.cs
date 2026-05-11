using Fmart.Application.Common;
using Fmart.Application.DTOs.Category;
using Fmart.Application.Interfaces;
using Fmart.Domain.Entities;

namespace Fmart.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync()
    {
        var categories = await _unitOfWork.Categories.GetAllWithSubCategoriesAsync();
        var dtos = categories.Select(MapToDto).ToList();
        return ApiResponse<List<CategoryDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return ApiResponse<CategoryDto>.ErrorResponse("Category not found.");

        return ApiResponse<CategoryDto>.SuccessResponse(MapToDto(category));
    }

    public async Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            CategoryName = dto.CategoryName,
            Description = dto.Description,
            ParentCategoryID = dto.ParentCategoryID,
            ImageUrl = dto.ImageUrl,
            DisplayOrder = dto.DisplayOrder,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<CategoryDto>.SuccessResponse(MapToDto(category), "Category created.");
    }

    public async Task<ApiResponse<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return ApiResponse<CategoryDto>.ErrorResponse("Category not found.");

        if (dto.CategoryName != null) category.CategoryName = dto.CategoryName;
        if (dto.Description != null) category.Description = dto.Description;
        if (dto.ParentCategoryID.HasValue) category.ParentCategoryID = dto.ParentCategoryID;
        if (dto.ImageUrl != null) category.ImageUrl = dto.ImageUrl;
        if (dto.IsActive.HasValue) category.IsActive = dto.IsActive.Value;
        if (dto.DisplayOrder.HasValue) category.DisplayOrder = dto.DisplayOrder.Value;

        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<CategoryDto>.SuccessResponse(MapToDto(category), "Category updated.");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return ApiResponse<string>.ErrorResponse("Category not found.");

        category.IsActive = false;
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Category deactivated.");
    }

    private static CategoryDto MapToDto(Category c) => new()
    {
        CategoryID = c.CategoryID,
        CategoryName = c.CategoryName,
        Description = c.Description,
        ParentCategoryID = c.ParentCategoryID,
        ParentCategoryName = c.ParentCategory?.CategoryName,
        ImageUrl = c.ImageUrl,
        IsActive = c.IsActive,
        DisplayOrder = c.DisplayOrder,
        SubCategories = c.SubCategories?.Select(MapToDto).ToList() ?? new()
    };
}
