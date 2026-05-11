using Fmart.Application.Common;
using Fmart.Application.DTOs.Product;

namespace Fmart.Application.Interfaces;

public interface IProductService
{
    Task<ApiResponse<ProductDto>> GetByIdAsync(int id);
    Task<ApiResponse<PagedResult<ProductDto>>> SearchAsync(ProductSearchDto dto);
    Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto dto);
    Task<ApiResponse<ProductDto>> UpdateAsync(int id, UpdateProductDto dto);
    Task<ApiResponse<string>> DeleteAsync(int id);
    Task<ApiResponse<ProductDto>> GetByBarcodeAsync(string barcode);
}
