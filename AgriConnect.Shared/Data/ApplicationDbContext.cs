using AgriConnect.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Shared.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // Farmer and Agriculture Officer entities

    public DbSet<Farmer> Farmers => Set<Farmer>();

    public DbSet<AgricultureOfficer> AgricultureOfficers
        => Set<AgricultureOfficer>();

    public DbSet<SupplyRequest> SupplyRequests
        => Set<SupplyRequest>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<CropListing> CropListings
        => Set<CropListing>();

    public DbSet<RequestVerification> RequestVerifications
        => Set<RequestVerification>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        // Farmer and Supply Request relationship

        modelBuilder.Entity<SupplyRequest>()
            .HasOne(x => x.Farmer)
            .WithMany(x => x.SupplyRequests)
            .HasForeignKey(x => x.FarmerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order and Quotation relationship

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Quotation)
            .WithOne()
            .HasForeignKey<Order>(x => x.QuotationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Decimal precision configurations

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