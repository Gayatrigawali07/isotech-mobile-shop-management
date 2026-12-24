using IsoTech.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<GSTSetting> GSTSettings => Set<GSTSetting>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleDetail> SaleDetails => Set<SaleDetail>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(e =>
        {
            e.HasKey(r => r.RoleId);
            e.HasIndex(r => r.RoleName).IsUnique();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.UserId);
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
            e.HasOne(u => u.Role)
             .WithMany(r => r.Users)
             .HasForeignKey(u => u.RoleId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Employee>(e =>
        {
            e.HasKey(emp => emp.EmployeeId);
            e.HasIndex(emp => emp.EmployeeCode).IsUnique();
            e.Property(emp => emp.Salary).HasPrecision(18, 2);
            e.HasOne(emp => emp.User)
             .WithOne(u => u.Employee)
             .HasForeignKey<Employee>(emp => emp.UserId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.HasKey(c => c.CategoryId);
            e.HasIndex(c => c.Slug).IsUnique();
        });

        modelBuilder.Entity<Supplier>(e =>
        {
            e.HasKey(s => s.SupplierId);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.HasKey(p => p.ProductId);
            e.HasIndex(p => p.SKU).IsUnique();
            e.HasIndex(p => p.Name);
            e.HasIndex(p => p.Brand);
            e.HasOne(p => p.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(p => p.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.Supplier)
             .WithMany(s => s.Products)
             .HasForeignKey(p => p.SupplierId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<StockTransaction>(e =>
        {
            e.HasKey(st => st.StockTransactionId);
            e.HasIndex(st => st.TransactionDate);
            e.HasOne(st => st.Product)
             .WithMany(p => p.StockTransactions)
             .HasForeignKey(st => st.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(st => st.PerformedByUser)
             .WithMany()
             .HasForeignKey(st => st.PerformedByUserId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(c => c.CustomerId);
            e.HasIndex(c => c.Phone);
        });

        modelBuilder.Entity<GSTSetting>(e =>
        {
            e.HasKey(g => g.GSTSettingId);
        });

        modelBuilder.Entity<Sale>(e =>
        {
            e.HasKey(s => s.SaleId);
            e.HasIndex(s => s.SaleNumber).IsUnique();
            e.HasIndex(s => s.SaleDate);
            e.HasOne(s => s.Customer)
             .WithMany(c => c.Sales)
             .HasForeignKey(s => s.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.BilledByUser)
             .WithMany()
             .HasForeignKey(s => s.BilledByUserId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<SaleDetail>(e =>
        {
            e.HasKey(sd => sd.SaleDetailId);
            e.HasOne(sd => sd.Sale)
             .WithMany(s => s.SaleDetails)
             .HasForeignKey(sd => sd.SaleId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(sd => sd.Product)
             .WithMany(p => p.SaleDetails)
             .HasForeignKey(sd => sd.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Invoice>(e =>
        {
            e.HasKey(i => i.InvoiceId);
            e.HasIndex(i => i.InvoiceNumber).IsUnique();
            e.HasOne(i => i.Sale)
             .WithOne(s => s.Invoice)
             .HasForeignKey<Invoice>(i => i.SaleId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WishlistItem>(e =>
        {
            e.HasKey(w => w.WishlistItemId);
            e.HasIndex(w => new { w.SessionKey, w.ProductId }).IsUnique();
            e.HasOne(w => w.Product)
             .WithMany()
             .HasForeignKey(w => w.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContactMessage>(e =>
        {
            e.HasKey(c => c.ContactMessageId);
            e.HasIndex(c => c.CreatedAt);
        });
    }
}
