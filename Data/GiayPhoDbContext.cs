using Microsoft.EntityFrameworkCore;

namespace GiayPho.Data;

public sealed class GiayPhoDbContext(DbContextOptions<GiayPhoDbContext> options) : DbContext(options)
{
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<ProductSizeEntity> ProductSizes => Set<ProductSizeEntity>();
    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();
    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductEntity>(entity =>
        {
            entity.ToTable("Products", table =>
            {
                table.HasCheckConstraint("CK_Products_OldPrice", "[OldPrice] > 0");
                table.HasCheckConstraint("CK_Products_Price", "[Price] > 0 AND [Price] <= [OldPrice]");
            });
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Name).HasMaxLength(200).IsRequired();
            entity.Property(product => product.Category).HasMaxLength(80).IsRequired();
            entity.Property(product => product.Description).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(product => product.Image).HasMaxLength(260).IsRequired();
            entity.Property(product => product.Brand).HasMaxLength(100).IsRequired();
            entity.Property(product => product.Gender).HasMaxLength(30).IsRequired();
            entity.HasMany(product => product.Sizes).WithOne(size => size.Product)
                .HasForeignKey(size => size.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductSizeEntity>(entity =>
        {
            entity.ToTable("ProductSizes", table => table.HasCheckConstraint("CK_ProductSizes_Size", "[Size] BETWEEN 30 AND 50"));
            entity.HasKey(size => new { size.ProductId, size.Size });
        });

        modelBuilder.Entity<AccountEntity>(entity =>
        {
            entity.ToTable("Accounts", table => table.HasCheckConstraint("CK_Accounts_Role", "[Role] IN (N'Admin', N'User')"));
            entity.HasKey(account => account.Id);
            entity.Property(account => account.Email).HasMaxLength(254).UseCollation("Latin1_General_100_CI_AS").IsRequired();
            entity.Property(account => account.DisplayName).HasMaxLength(80).IsRequired();
            entity.Property(account => account.PasswordHash).HasMaxLength(512).IsRequired();
            entity.Property(account => account.Role).HasMaxLength(10).IsRequired();
            entity.HasIndex(account => account.Email).IsUnique();
        });

        modelBuilder.Entity<OrderEntity>(entity =>
        {
            entity.ToTable("Orders", table =>
            {
                table.HasCheckConstraint("CK_Orders_TotalAmount", "[TotalAmount] >= 0");
                table.HasCheckConstraint("CK_Orders_Status", "[Status] IN (N'New', N'Shipped', N'Paid', N'Cancelled')");
            });
            entity.HasKey(order => order.Id);
            entity.Property(order => order.OrderNumber).HasMaxLength(40).IsRequired();
            entity.HasIndex(order => order.OrderNumber).IsUnique();
            entity.Property(order => order.CustomerName).HasMaxLength(80).IsRequired();
            entity.Property(order => order.CustomerEmail).HasMaxLength(254).IsRequired();
            entity.Property(order => order.CreatedAt).HasColumnType("datetime2");
            entity.Property(order => order.Status).HasMaxLength(20).IsRequired();
            entity.HasIndex(order => order.CreatedAt);
            entity.HasIndex(order => new { order.Status, order.CreatedAt });
            entity.HasMany(order => order.Items).WithOne(item => item.Order)
                .HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItemEntity>(entity =>
        {
            entity.ToTable("OrderItems", table =>
            {
                table.HasCheckConstraint("CK_OrderItems_Size", "[Size] IS NULL OR [Size] BETWEEN 30 AND 50");
                table.HasCheckConstraint("CK_OrderItems_UnitPrice", "[UnitPrice] >= 0");
                table.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] BETWEEN 1 AND 99");
            });
            entity.HasKey(item => item.Id);
            entity.Property(item => item.ProductName).HasMaxLength(200).IsRequired();
            entity.HasIndex(item => item.OrderId);
            entity.HasOne(item => item.Product).WithMany().HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
