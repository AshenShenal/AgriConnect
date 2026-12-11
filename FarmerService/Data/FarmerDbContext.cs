
using Microsoft.EntityFrameworkCore;
using FarmerService.Entities;

namespace FarmerService.Data
{
    public class FarmerDbContext : DbContext
    {
        public FarmerDbContext(
            DbContextOptions<FarmerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Farmer> Farmers { get; set; }

        public DbSet<SupplyRequest> SupplyRequests { get; set; }

        public DbSet<CropListing> CropListings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CropListing>()
                .Property(c => c.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CropListing>()
                .Property(c => c.PricePerKg)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CropListing>()
                .HasOne<Farmer>()
                .WithMany()
                .HasForeignKey(c => c.FarmerId);
        }
    }
}
