using Fmart.Application.Common;
using Fmart.Application.DTOs.Product;
using Fmart.Application.Interfaces;
using Fmart.Domain.Entities;

namespace Fmart.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetWithDetailsAsync(id);
        if (product == null)
            return ApiResponse<ProductDto>.ErrorResponse("Product not found.");

        return ApiResponse<ProductDto>.SuccessResponse(MapToDto(product));
    }

    public async Task<ApiResponse<PagedResult<ProductDto>>> SearchAsync(ProductSearchDto dto)
    {
        var (products, totalCount) = await _unitOfWork.Products.SearchAsync(
            dto.Keyword, dto.CategoryID, dto.Brand,
            dto.MinPrice, dto.MaxPrice, dto.PageNumber, dto.PageSize);

        var result = new PagedResult<ProductDto>
        {
            Items = products.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            PageNumber = dto.PageNumber,
            PageSize = dto.PageSize
        };

        return ApiResponse<PagedResult<ProductDto>>.SuccessResponse(result);
    }

    public async Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            SKU = dto.SKU,
            Barcode = dto.Barcode,
            CategoryID = dto.CategoryID,
            SupplierID = dto.SupplierID,
            Description = dto.Description,
            Unit = dto.Unit,
            CostPrice = dto.CostPrice,
            SellingPrice = dto.SellingPrice,
            MinStockLevel = dto.MinStockLevel,
            Weight = dto.Weight,
            Dimensions = dto.Dimensions,
            ExpiryDays = dto.ExpiryDays,
            Brand = dto.Brand,
            Origin = dto.Origin,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        // Create initial inventory record
        var inventory = new Inventory
        {
            ProductID = product.ProductID,
            CurrentStock = 0,
            ReservedStock = 0,
            LastStockUpdate = DateTime.UtcNow
        };
        await _unitOfWork.Inventories.AddAsync(inventory);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<ProductDto>.SuccessResponse(MapToDto(product), "Product created.");
    }

    public async Task<ApiResponse<ProductDto>> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return ApiResponse<ProductDto>.ErrorResponse("Product not found.");

        if (dto.ProductName != null) product.ProductName = dto.ProductName;
        if (dto.SKU != null) product.SKU = dto.SKU;
        if (dto.Barcode != null) product.Barcode = dto.Barcode;
        if (dto.CategoryID.HasValue) product.CategoryID = dto.CategoryID.Value;
        if (dto.SupplierID.HasValue) product.SupplierID = dto.SupplierID.Value;
        if (dto.Description != null) product.Description = dto.Description;
        if (dto.Unit != null) product.Unit = dto.Unit;
        if (dto.CostPrice.HasValue) product.CostPrice = dto.CostPrice.Value;
        if (dto.SellingPrice.HasValue) product.SellingPrice = dto.SellingPrice.Value;
        if (dto.MinStockLevel.HasValue) product.MinStockLevel = dto.MinStockLevel.Value;
        if (dto.IsActive.HasValue) product.IsActive = dto.IsActive.Value;
        if (dto.Weight.HasValue) product.Weight = dto.Weight;
        if (dto.Dimensions != null) product.Dimensions = dto.Dimensions;
        if (dto.ExpiryDays.HasValue) product.ExpiryDays = dto.ExpiryDays;
        if (dto.Brand != null) product.Brand = dto.Brand;
        if (dto.Origin != null) product.Origin = dto.Origin;
        product.LastUpdated = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<ProductDto>.SuccessResponse(MapToDto(product), "Product updated.");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return ApiResponse<string>.ErrorResponse("Product not found.");

        product.IsActive = false;
        product.LastUpdated = DateTime.UtcNow;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Product deactivated.");
    }

    public async Task<ApiResponse<ProductDto>> GetByBarcodeAsync(string barcode)
    {
        var product = await _unitOfWork.Products.GetByBarcodeAsync(barcode);
        if (product == null)
            return ApiResponse<ProductDto>.ErrorResponse("Product not found.");

        return ApiResponse<ProductDto>.SuccessResponse(MapToDto(product));
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        ProductID = p.ProductID,
        ProductName = p.ProductName,
        SKU = p.SKU,
        Barcode = p.Barcode,
        CategoryID = p.CategoryID,
        CategoryName = p.Category?.CategoryName,
        SupplierID = p.SupplierID,
        SupplierName = p.Supplier?.SupplierName,
        Description = p.Description,
        Unit = p.Unit,
        CostPrice = p.CostPrice,
        SellingPrice = p.SellingPrice,
        MinStockLevel = p.MinStockLevel,
        IsActive = p.IsActive,
        Weight = p.Weight,
        Dimensions = p.Dimensions,
        ExpiryDays = p.ExpiryDays,
        Brand = p.Brand,
        Origin = p.Origin,
        CurrentStock = p.Inventory?.CurrentStock ?? 0,
        Images = p.Images?.Select(i => new ProductImageDto
        {
            ImageID = i.ImageID,
            ImageUrl = i.ImageUrl,
            AltText = i.AltText,
            IsMainImage = i.IsMainImage,
            DisplayOrder = i.DisplayOrder
        }).ToList() ?? new()
    };
}
