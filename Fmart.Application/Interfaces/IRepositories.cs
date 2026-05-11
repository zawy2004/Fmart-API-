using Fmart.Domain.Entities;

namespace Fmart.Application.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail);
    Task<bool> ExistsAsync(string username, string email);
}

public interface IRoleRepository : IGenericRepository<Role>
{
    Task<Role?> GetByNameAsync(string roleName);
}

public interface IProductRepository : IGenericRepository<Product>
{
    Task<Product?> GetWithDetailsAsync(int id);
    Task<(IEnumerable<Product> Products, int TotalCount)> SearchAsync(
        string? keyword, int? categoryId, string? brand,
        decimal? minPrice, decimal? maxPrice, int pageNumber, int pageSize);
    Task<Product?> GetByBarcodeAsync(string barcode);
}

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IEnumerable<Category>> GetAllWithSubCategoriesAsync();
}

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<Order?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
    Task<string> GenerateOrderNumberAsync();
}

public interface ICartRepository : IGenericRepository<ShoppingCart>
{
    Task<IEnumerable<ShoppingCart>> GetByUserIdAsync(int userId);
    Task<ShoppingCart?> GetByUserAndProductAsync(int userId, int productId);
    Task ClearCartAsync(int userId);
}

public interface IReviewRepository : IGenericRepository<Review>
{
    Task<IEnumerable<Review>> GetByProductIdAsync(int productId);
    Task<bool> HasUserReviewedAsync(int userId, int productId);
}

public interface IInventoryRepository : IGenericRepository<Inventory>
{
    Task<Inventory?> GetByProductIdAsync(int productId);
    Task<IEnumerable<Inventory>> GetLowStockAsync();
}

public interface IPaymentRepository : IGenericRepository<Payment>
{
    Task<IEnumerable<Payment>> GetByOrderIdAsync(int orderId);
}

public interface ICouponRepository : IGenericRepository<Coupon>
{
    Task<Coupon?> GetByCodeAsync(string code);
}

public interface IPromotionRepository : IGenericRepository<Promotion>
{
    Task<IEnumerable<Promotion>> GetActivePromotionsAsync();
}

public interface ISupplierRepository : IGenericRepository<Supplier>
{
}
