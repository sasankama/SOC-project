using AgriConnect.Officer.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Officer.API.Data
{
    public class OfficerDbContext : DbContext
    {
        public OfficerDbContext(DbContextOptions<OfficerDbContext> options)
            : base(options)
        {
        }

        public DbSet<CropListing> CropListings => Set<CropListing>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CropListing>(entity =>
            {
                entity.ToTable("CropListings");
                entity.Property(listing => listing.QuantityKg).HasColumnType("decimal(18,2)");
                entity.Property(listing => listing.PricePerKg).HasColumnType("decimal(18,2)");
                entity.Property(listing => listing.Status)
                    .HasMaxLength(20)
                    .HasDefaultValue("Pending");
            });
        }
    }
}
