using System.ComponentModel.DataAnnotations;

namespace Fmart.Application.DTOs.Category;

public class CategoryDto
{
    public int CategoryID { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentCategoryID { get; set; }
    public string? ParentCategoryName { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public List<CategoryDto> SubCategories { get; set; } = new();
}

public class CreateCategoryDto
{
    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentCategoryID { get; set; }
    public string? ImageUrl { get; set; }
    public int DisplayOrder { get; set; }
}

public class UpdateCategoryDto
{
    [MaxLength(100)]
    public string? CategoryName { get; set; }
    public string? Description { get; set; }
    public int? ParentCategoryID { get; set; }
    public string? ImageUrl { get; set; }
    public bool? IsActive { get; set; }
    public int? DisplayOrder { get; set; }
}
