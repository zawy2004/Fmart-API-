using Fmart.Application.Interfaces;
using Fmart.Infrastructure.Data;

namespace Fmart.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly FmartDbContext _context;

    public UnitOfWork(FmartDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        Roles = new RoleRepository(context);
        Products = new ProductRepository(context);
        Categories = new CategoryRepository(context);
        Orders = new OrderRepository(context);
        Carts = new CartRepository(context);
        Reviews = new ReviewRepository(context);
        Inventories = new InventoryRepository(context);
        Payments = new PaymentRepository(context);
        Coupons = new CouponRepository(context);
        Promotions = new PromotionRepository(context);
        Suppliers = new SupplierRepository(context);
    }

    public IUserRepository Users { get; }
    public IRoleRepository Roles { get; }
    public IProductRepository Products { get; }
    public ICategoryRepository Categories { get; }
    public IOrderRepository Orders { get; }
    public ICartRepository Carts { get; }
    public IReviewRepository Reviews { get; }
    public IInventoryRepository Inventories { get; }
    public IPaymentRepository Payments { get; }
    public ICouponRepository Coupons { get; }
    public IPromotionRepository Promotions { get; }
    public ISupplierRepository Suppliers { get; }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
