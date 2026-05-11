using Fmart.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fmart.Infrastructure.Data;

public class FmartDbContext : DbContext
{
    public FmartDbContext(DbContextOptions<FmartDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<ShoppingCart> ShoppingCarts => Set<ShoppingCart>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromotionProduct> PromotionProducts => Set<PromotionProduct>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CouponUsage> CouponUsages => Set<CouponUsage>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<ProductRecommendation> ProductRecommendations => Set<ProductRecommendation>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<ImportReceipt> ImportReceipts => Set<ImportReceipt>();
    public DbSet<ImportDetail> ImportDetails => Set<ImportDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.UserID);
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.Email).HasMaxLength(100).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
            e.Property(u => u.FullName).HasMaxLength(100);
            e.Property(u => u.PhoneNumber).HasMaxLength(20);
            e.Property(u => u.Address).HasMaxLength(500);
            e.Property(u => u.ProfileImageUrl).HasMaxLength(500);
            e.Property(u => u.StudentID).HasMaxLength(20);
            e.Property(u => u.Department).HasMaxLength(100);
            e.HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleID);
        });

        // Role
        modelBuilder.Entity<Role>(e =>
        {
            e.HasKey(r => r.RoleID);
            e.HasIndex(r => r.RoleName).IsUnique();
            e.Property(r => r.RoleName).HasMaxLength(50).IsRequired();
        });

        // Category
        modelBuilder.Entity<Category>(e =>
        {
            e.HasKey(c => c.CategoryID);
            e.Property(c => c.CategoryName).HasMaxLength(100).IsRequired();
            e.Property(c => c.Description).HasMaxLength(500);
            e.Property(c => c.ImageUrl).HasMaxLength(500);
            e.HasOne(c => c.ParentCategory).WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryID).OnDelete(DeleteBehavior.Restrict);
        });

        // Supplier
        modelBuilder.Entity<Supplier>(e =>
        {
            e.HasKey(s => s.SupplierID);
            e.Property(s => s.SupplierName).HasMaxLength(200).IsRequired();
            e.Property(s => s.ContactPerson).HasMaxLength(100);
            e.Property(s => s.PhoneNumber).HasMaxLength(20);
            e.Property(s => s.Email).HasMaxLength(100);
            e.Property(s => s.Address).HasMaxLength(500);
            e.Property(s => s.TaxCode).HasMaxLength(50);
            e.Property(s => s.Notes).HasMaxLength(1000);
        });

        // Product
        modelBuilder.Entity<Product>(e =>
        {
            e.HasKey(p => p.ProductID);
            e.Property(p => p.ProductName).HasMaxLength(200).IsRequired();
            e.Property(p => p.SKU).HasMaxLength(50);
            e.Property(p => p.Barcode).HasMaxLength(50);
            e.Property(p => p.Description).HasMaxLength(2000);
            e.Property(p => p.Unit).HasMaxLength(20);
            e.Property(p => p.CostPrice).HasColumnType("decimal(18,2)");
            e.Property(p => p.SellingPrice).HasColumnType("decimal(18,2)");
            e.Property(p => p.Weight).HasColumnType("decimal(10,2)");
            e.Property(p => p.Dimensions).HasMaxLength(50);
            e.Property(p => p.Brand).HasMaxLength(100);
            e.Property(p => p.Origin).HasMaxLength(100);
            e.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryID);
            e.HasOne(p => p.Supplier).WithMany(s => s.Products).HasForeignKey(p => p.SupplierID);
            e.HasIndex(p => p.Barcode);
            e.HasIndex(p => p.SKU);
        });

        // ProductImage
        modelBuilder.Entity<ProductImage>(e =>
        {
            e.HasKey(i => i.ImageID);
            e.Property(i => i.ImageUrl).HasMaxLength(500).IsRequired();
            e.Property(i => i.AltText).HasMaxLength(200);
            e.HasOne(i => i.Product).WithMany(p => p.Images).HasForeignKey(i => i.ProductID);
        });

        // Inventory
        modelBuilder.Entity<Inventory>(e =>
        {
            e.HasKey(i => i.InventoryID);
            e.Property(i => i.Location).HasMaxLength(100);
            e.HasOne(i => i.Product).WithOne(p => p.Inventory).HasForeignKey<Inventory>(i => i.ProductID);
        });

        // StockMovement
        modelBuilder.Entity<StockMovement>(e =>
        {
            e.HasKey(s => s.MovementID);
            e.Property(s => s.Reason).HasMaxLength(500);
            e.Property(s => s.ReferenceType).HasMaxLength(50);
            e.Property(s => s.Notes).HasMaxLength(1000);
            e.Property(s => s.UnitCost).HasColumnType("decimal(18,2)");
            e.HasOne(s => s.Product).WithMany().HasForeignKey(s => s.ProductID);
            e.HasOne(s => s.Creator).WithMany().HasForeignKey(s => s.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // Order
        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(o => o.OrderID);
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.Property(o => o.OrderNumber).HasMaxLength(20).IsRequired();
            e.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            e.Property(o => o.DiscountAmount).HasColumnType("decimal(18,2)");
            e.Property(o => o.TaxAmount).HasColumnType("decimal(18,2)");
            e.Property(o => o.FinalAmount).HasColumnType("decimal(18,2)");
            e.Property(o => o.DeliveryAddress).HasMaxLength(500);
            e.Property(o => o.Notes).HasMaxLength(1000);
            e.HasOne(o => o.Customer).WithMany(u => u.CustomerOrders).HasForeignKey(o => o.CustomerID).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Processor).WithMany().HasForeignKey(o => o.ProcessedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // OrderDetail
        modelBuilder.Entity<OrderDetail>(e =>
        {
            e.HasKey(d => d.OrderDetailID);
            e.Property(d => d.UnitPrice).HasColumnType("decimal(18,2)");
            e.Property(d => d.DiscountPercent).HasColumnType("decimal(5,2)");
            e.Property(d => d.DiscountAmount).HasColumnType("decimal(18,2)");
            e.Property(d => d.TotalPrice).HasColumnType("decimal(18,2)");
            e.HasOne(d => d.Order).WithMany(o => o.OrderDetails).HasForeignKey(d => d.OrderID);
            e.HasOne(d => d.Product).WithMany(p => p.OrderDetails).HasForeignKey(d => d.ProductID);
        });

        // ShoppingCart
        modelBuilder.Entity<ShoppingCart>(e =>
        {
            e.HasKey(c => c.CartID);
            e.HasOne(c => c.User).WithMany(u => u.ShoppingCarts).HasForeignKey(c => c.UserID);
            e.HasOne(c => c.Product).WithMany(p => p.ShoppingCarts).HasForeignKey(c => c.ProductID);
        });

        // Payment
        modelBuilder.Entity<Payment>(e =>
        {
            e.HasKey(p => p.PaymentID);
            e.Property(p => p.PaymentProvider).HasMaxLength(100);
            e.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            e.Property(p => p.TransactionID).HasMaxLength(100);
            e.Property(p => p.Notes).HasMaxLength(1000);
            e.HasOne(p => p.Order).WithMany(o => o.Payments).HasForeignKey(p => p.OrderID);
            e.HasOne(p => p.Processor).WithMany().HasForeignKey(p => p.ProcessedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // Promotion
        modelBuilder.Entity<Promotion>(e =>
        {
            e.HasKey(p => p.PromotionID);
            e.Property(p => p.PromotionName).HasMaxLength(200).IsRequired();
            e.Property(p => p.Description).HasMaxLength(1000);
            e.Property(p => p.DiscountValue).HasColumnType("decimal(18,2)");
            e.Property(p => p.MinOrderAmount).HasColumnType("decimal(18,2)");
            e.Property(p => p.MaxDiscountAmount).HasColumnType("decimal(18,2)");
            e.HasOne(p => p.Creator).WithMany().HasForeignKey(p => p.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // PromotionProduct
        modelBuilder.Entity<PromotionProduct>(e =>
        {
            e.HasKey(pp => pp.PromotionProductID);
            e.HasOne(pp => pp.Promotion).WithMany(p => p.PromotionProducts).HasForeignKey(pp => pp.PromotionID);
            e.HasOne(pp => pp.Product).WithMany().HasForeignKey(pp => pp.ProductID).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(pp => pp.Category).WithMany().HasForeignKey(pp => pp.CategoryID).OnDelete(DeleteBehavior.Restrict);
        });

        // Coupon
        modelBuilder.Entity<Coupon>(e =>
        {
            e.HasKey(c => c.CouponID);
            e.HasIndex(c => c.CouponCode).IsUnique();
            e.Property(c => c.CouponCode).HasMaxLength(50).IsRequired();
            e.Property(c => c.CouponName).HasMaxLength(100).IsRequired();
            e.Property(c => c.Description).HasMaxLength(1000);
            e.Property(c => c.DiscountValue).HasColumnType("decimal(18,2)");
            e.Property(c => c.MinOrderAmount).HasColumnType("decimal(18,2)");
            e.Property(c => c.MaxDiscountAmount).HasColumnType("decimal(18,2)");
            e.HasOne(c => c.Creator).WithMany().HasForeignKey(c => c.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // CouponUsage
        modelBuilder.Entity<CouponUsage>(e =>
        {
            e.HasKey(cu => cu.UsageID);
            e.Property(cu => cu.DiscountAmount).HasColumnType("decimal(18,2)");
            e.HasOne(cu => cu.Coupon).WithMany(c => c.Usages).HasForeignKey(cu => cu.CouponID);
            e.HasOne(cu => cu.User).WithMany().HasForeignKey(cu => cu.UserID).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(cu => cu.Order).WithMany().HasForeignKey(cu => cu.OrderID).OnDelete(DeleteBehavior.Restrict);
        });

        // Review
        modelBuilder.Entity<Review>(e =>
        {
            e.HasKey(r => r.ReviewID);
            e.Property(r => r.ReviewTitle).HasMaxLength(200);
            e.Property(r => r.ReviewContent).HasMaxLength(2000);
            e.HasOne(r => r.Product).WithMany(p => p.Reviews).HasForeignKey(r => r.ProductID);
            e.HasOne(r => r.User).WithMany(u => u.Reviews).HasForeignKey(r => r.UserID).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Approver).WithMany().HasForeignKey(r => r.ApprovedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // Wishlist
        modelBuilder.Entity<Wishlist>(e =>
        {
            e.HasKey(w => w.WishlistID);
            e.HasOne(w => w.User).WithMany(u => u.Wishlists).HasForeignKey(w => w.UserID);
            e.HasOne(w => w.Product).WithMany(p => p.Wishlists).HasForeignKey(w => w.ProductID);
        });

        // ProductRecommendation
        modelBuilder.Entity<ProductRecommendation>(e =>
        {
            e.HasKey(pr => pr.RecommendationID);
            e.Property(pr => pr.RecommendationType).HasMaxLength(50);
            e.Property(pr => pr.Score).HasColumnType("decimal(5,2)");
            e.HasOne(pr => pr.User).WithMany(u => u.Recommendations).HasForeignKey(pr => pr.UserID);
            e.HasOne(pr => pr.Product).WithMany().HasForeignKey(pr => pr.ProductID);
        });

        // Warehouse
        modelBuilder.Entity<Warehouse>(e =>
        {
            e.HasKey(w => w.WarehouseID);
            e.Property(w => w.WarehouseName).HasMaxLength(200).IsRequired();
            e.Property(w => w.Location).HasMaxLength(500);
        });

        // ImportReceipt
        modelBuilder.Entity<ImportReceipt>(e =>
        {
            e.HasKey(ir => ir.ImportID);
            e.Property(ir => ir.Notes).HasMaxLength(1000);
            e.HasOne(ir => ir.Supplier).WithMany(s => s.ImportReceipts).HasForeignKey(ir => ir.SupplierID);
            e.HasOne(ir => ir.Warehouse).WithMany(w => w.ImportReceipts).HasForeignKey(ir => ir.WarehouseID);
        });

        // ImportDetail
        modelBuilder.Entity<ImportDetail>(e =>
        {
            e.HasKey(id => id.ImportDetailID);
            e.Property(id => id.UnitPrice).HasColumnType("decimal(18,2)");
            e.HasOne(id => id.ImportReceipt).WithMany(ir => ir.ImportDetails).HasForeignKey(id => id.ImportID);
            e.HasOne(id => id.Product).WithMany().HasForeignKey(id => id.ProductID);
        });

        // Seed Roles
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleID = 1, RoleName = "Admin" },
            new Role { RoleID = 2, RoleName = "Customer" },
            new Role { RoleID = 3, RoleName = "Staff" },
            new Role { RoleID = 4, RoleName = "Management" }
        );
    }
}
