using Fmart.Application.Interfaces;
using Fmart.Domain.Entities;
using Fmart.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Fmart.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(FmartDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameAsync(string username)
        => await _dbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == username);

    public async Task<User?> GetByEmailAsync(string email)
        => await _dbSet.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail)
        => await _dbSet.Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail);

    public async Task<bool> ExistsAsync(string username, string email)
        => await _dbSet.AnyAsync(u => u.Username == username || u.Email == email);
}

public class RoleRepository : GenericRepository<Role>, IRoleRepository
{
    public RoleRepository(FmartDbContext context) : base(context) { }

    public async Task<Role?> GetByNameAsync(string roleName)
        => await _dbSet.FirstOrDefaultAsync(r => r.RoleName == roleName);
}

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(FmartDbContext context) : base(context) { }

    public async Task<Product?> GetWithDetailsAsync(int id)
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Images)
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.ProductID == id);

    public async Task<(IEnumerable<Product> Products, int TotalCount)> SearchAsync(
        string? keyword, int? categoryId, string? brand,
        decimal? minPrice, decimal? maxPrice, int pageNumber, int pageSize)
    {
        var query = _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Include(p => p.Inventory)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.ProductName.Contains(keyword) || (p.Description != null && p.Description.Contains(keyword)));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryID == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(brand))
            query = query.Where(p => p.Brand != null && p.Brand == brand);

        if (minPrice.HasValue)
            query = query.Where(p => p.SellingPrice >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.SellingPrice <= maxPrice.Value);

        var totalCount = await query.CountAsync();
        var products = await query
            .OrderBy(p => p.ProductName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (products, totalCount);
    }

    public async Task<Product?> GetByBarcodeAsync(string barcode)
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.Barcode == barcode);
}

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(FmartDbContext context) : base(context) { }

    public async Task<IEnumerable<Category>> GetAllWithSubCategoriesAsync()
        => await _dbSet
            .Include(c => c.SubCategories)
            .Where(c => c.ParentCategoryID == null)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
}

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(FmartDbContext context) : base(context) { }

    public async Task<Order?> GetWithDetailsAsync(int id)
        => await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderID == id);

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId)
        => await _dbSet
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .Where(o => o.CustomerID == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<string> GenerateOrderNumberAsync()
    {
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var count = await _dbSet.CountAsync(o => o.OrderNumber.StartsWith("FM" + today)) + 1;
        return $"FM{today}{count:D4}";
    }
}

public class CartRepository : GenericRepository<ShoppingCart>, ICartRepository
{
    public CartRepository(FmartDbContext context) : base(context) { }

    public async Task<IEnumerable<ShoppingCart>> GetByUserIdAsync(int userId)
        => await _dbSet
            .Include(c => c.Product).ThenInclude(p => p.Images)
            .Where(c => c.UserID == userId)
            .ToListAsync();

    public async Task<ShoppingCart?> GetByUserAndProductAsync(int userId, int productId)
        => await _dbSet.FirstOrDefaultAsync(c => c.UserID == userId && c.ProductID == productId);

    public async Task ClearCartAsync(int userId)
    {
        var items = await _dbSet.Where(c => c.UserID == userId).ToListAsync();
        _dbSet.RemoveRange(items);
    }
}

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(FmartDbContext context) : base(context) { }

    public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId)
        => await _dbSet
            .Include(r => r.User)
            .Include(r => r.Product)
            .Where(r => r.ProductID == productId && r.IsApproved)
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync();

    public async Task<bool> HasUserReviewedAsync(int userId, int productId)
        => await _dbSet.AnyAsync(r => r.UserID == userId && r.ProductID == productId);
}

public class InventoryRepository : GenericRepository<Inventory>, IInventoryRepository
{
    public InventoryRepository(FmartDbContext context) : base(context) { }

    public async Task<Inventory?> GetByProductIdAsync(int productId)
        => await _dbSet.Include(i => i.Product).FirstOrDefaultAsync(i => i.ProductID == productId);

    public async Task<IEnumerable<Inventory>> GetLowStockAsync()
        => await _dbSet
            .Include(i => i.Product)
            .Where(i => i.CurrentStock <= i.Product.MinStockLevel)
            .ToListAsync();
}

public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(FmartDbContext context) : base(context) { }

    public async Task<IEnumerable<Payment>> GetByOrderIdAsync(int orderId)
        => await _dbSet.Include(p => p.Order).Where(p => p.OrderID == orderId).ToListAsync();
}

public class CouponRepository : GenericRepository<Coupon>, ICouponRepository
{
    public CouponRepository(FmartDbContext context) : base(context) { }

    public async Task<Coupon?> GetByCodeAsync(string code)
        => await _dbSet.FirstOrDefaultAsync(c => c.CouponCode == code);
}

public class PromotionRepository : GenericRepository<Promotion>, IPromotionRepository
{
    public PromotionRepository(FmartDbContext context) : base(context) { }

    public async Task<IEnumerable<Promotion>> GetActivePromotionsAsync()
        => await _dbSet
            .Where(p => p.IsActive && p.StartDate <= DateTime.UtcNow && p.EndDate >= DateTime.UtcNow)
            .ToListAsync();
}

public class SupplierRepository : GenericRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(FmartDbContext context) : base(context) { }
}
