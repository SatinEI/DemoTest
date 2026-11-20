using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace WpfApp1;

public partial class TestdeSatineiContext : DbContext
{
    public TestdeSatineiContext() { }

    public TestdeSatineiContext(DbContextOptions<TestdeSatineiContext> options) : base(options) { }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderProduct> OrderProducts => Set<OrderProduct>();
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
    public DbSet<PickUpPoint> PickUpPoints => Set<PickUpPoint>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        var connection = Environment.GetEnvironmentVariable("DEMOEX_CONNECTION_STRING") ??
            "Server=SATINEI;Database=Demoex_1;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5";
        try
        {
            var settings = new SqlConnectionStringBuilder(connection);
            if (string.IsNullOrWhiteSpace(settings.DataSource) || string.IsNullOrWhiteSpace(settings.InitialCatalog))
                throw new ArgumentException();
            optionsBuilder.UseSqlServer(settings.ConnectionString);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException("Проверьте сервер и имя базы в DEMOEX_CONNECTION_STRING и повторите попытку.");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("Manufactorers$", "dbo");
            entity.Property(e => e.Id).HasColumnName("ManufactorerID").ValueGeneratedNever();
            entity.Property(e => e.Name).HasColumnName("ManufactorerName").HasMaxLength(255)
                .HasConversion(value => value, value => value == null ? null : value.Trim());
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Suppliers$", "dbo");
            entity.Property(e => e.Id).HasColumnName("SupplierID").ValueGeneratedNever();
            entity.Property(e => e.Name).HasColumnName("SupplierName").HasMaxLength(255);
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("Categories$", "dbo");
            entity.Property(e => e.Id).HasColumnName("CategoryID").ValueGeneratedNever();
            entity.Property(e => e.Name).HasColumnName("CategoryName").HasMaxLength(255);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles$", "dbo");
            entity.Property(e => e.Id).HasColumnName("RoleID").ValueGeneratedNever();
            entity.Property(e => e.Name).HasColumnName("RoleName").HasMaxLength(255);
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.ToTable("Statuses$", "dbo");
            entity.Property(e => e.Id).HasColumnName("StatusID").ValueGeneratedNever();
            entity.Property(e => e.Name).HasColumnName("StatusName").HasMaxLength(255)
                .HasConversion(value => value, value => value == null ? null : value.Trim());
        });

        modelBuilder.Entity<PickUpPoint>(entity =>
        {
            entity.ToTable("Adresses$", "dbo");
            entity.Property(e => e.Id).HasColumnName("AddressID").ValueGeneratedNever();
            entity.Property(e => e.Address).HasColumnName("AddressName").HasMaxLength(255);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users$", "dbo");
            entity.Property(e => e.Id).HasColumnName("UserID").ValueGeneratedNever();
            entity.Property(e => e.FullName).HasColumnName("Name").HasMaxLength(255);
            entity.Property(e => e.Login).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.HasIndex(e => e.Login).IsUnique();
            entity.HasOne(e => e.Role).WithMany(e => e.Users).HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products$", "dbo");
            entity.Property(e => e.Id).HasColumnName("ProductID").ValueGeneratedNever();
            entity.Property(e => e.Article).HasColumnName("Articule").HasMaxLength(255);
            entity.Property(e => e.Name).HasColumnName("ProductName").HasMaxLength(255);
            entity.Property(e => e.Unit).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnName("Цена").HasConversion<double>().HasColumnType("float");
            entity.Property(e => e.ProviderId).HasColumnName("SupplierID");
            entity.Property(e => e.ManufacturerId).HasColumnName("ManufactorerID");
            entity.Property(e => e.CurrentDiscount).HasColumnName("Discount");
            entity.Property(e => e.Count).HasColumnName("Quantity");
            entity.Property(e => e.Description).HasColumnName("Product Info").HasMaxLength(255);
            entity.Property(e => e.PhotoPath).HasColumnName("Image").HasMaxLength(255);
            entity.HasIndex(e => e.Article).IsUnique();
            entity.HasOne(e => e.Category).WithMany(e => e.Products).HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(e => e.Manufacturer).WithMany(e => e.ProductManufacturers).HasForeignKey(e => e.ManufacturerId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(e => e.Provider).WithMany().HasForeignKey(e => e.ProviderId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders$", "dbo");
            entity.Property(e => e.OrderId).ValueGeneratedNever();
            entity.Property(e => e.OrderedDate).HasColumnName("Order Date").HasColumnType("datetime");
            entity.Property(e => e.DeliveryDate).HasColumnName("Delivery Date").HasColumnType("datetime");
            entity.Property(e => e.PickUpPointId).HasColumnName("AdressID");
            entity.HasOne(e => e.PickUpPoint).WithMany(e => e.Orders).HasForeignKey(e => e.PickUpPointId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(e => e.Status).WithMany(e => e.Orders).HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(e => e.User).WithMany(e => e.Orders).HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<OrderProduct>(entity =>
        {
            entity.ToTable("OrderItems$", "dbo");
            entity.HasKey(e => new { e.OrderId, e.ProductId });
            entity.Property(e => e.Count).HasColumnName("Quantity");
            entity.HasOne(e => e.Order).WithMany(e => e.OrderProducts).HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(e => e.Product).WithMany(e => e.OrderProducts).HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
