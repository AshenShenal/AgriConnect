using AgriConnect.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Shared.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    
    public DbSet<User> Users => Set<User>();

    public DbSet<Farmer> Farmers => Set<Farmer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();

    public DbSet<AgricultureOfficer> AgricultureOfficers
        => Set<AgricultureOfficer>();

    public DbSet<SupplyRequest> SupplyRequests
        => Set<SupplyRequest>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<Quotation> Quotations => Set<Quotation>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<CropListing> CropListings
        => Set<CropListing>();

    public DbSet<RequestVerification> RequestVerifications
        => Set<RequestVerification>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
      
    modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<User>().Property(x => x.Role).HasMaxLength(30);

        modelBuilder.Entity<SupplyRequest>()
            .HasOne(x => x.Farmer)
            .WithMany(x => x.SupplyRequests)
            .HasForeignKey(x => x.FarmerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Quotation>()
            .HasOne(x => x.SupplyRequest)
            .WithMany(x => x.Quotations)
            .HasForeignKey(x => x.SupplyRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Quotation>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.Quotations)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);


        

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Quotation)
            .WithOne()
            .HasForeignKey<Order>(x => x.QuotationId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Delivery>()
            .HasOne(x => x.Order)
            .WithOne(x => x.Delivery)
            .HasForeignKey<Delivery>(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        
        modelBuilder.Entity<Inventory>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Quotation>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Quotation>().Property(x => x.TotalAmount).HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CropListing>()
            .Property(x => x.Quantity)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CropListing>()
            .Property(x => x.PricePerKg)
            .HasPrecision(18, 2);

        base.OnModelCreating(modelBuilder);
    }
}