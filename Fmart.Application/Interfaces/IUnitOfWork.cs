namespace Fmart.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IRoleRepository Roles { get; }
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    IOrderRepository Orders { get; }
    ICartRepository Carts { get; }
    IReviewRepository Reviews { get; }
    IInventoryRepository Inventories { get; }
    IPaymentRepository Payments { get; }
    ICouponRepository Coupons { get; }
    IPromotionRepository Promotions { get; }
    ISupplierRepository Suppliers { get; }
    Task<int> SaveChangesAsync();
}
