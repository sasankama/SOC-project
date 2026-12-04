
using Microsoft.EntityFrameworkCore;
using AgriConnect.Farmer.API.Models;

namespace AgriConnect.Farmer.API.Data
{
    public class FarmerDbContext : DbContext
    {
        public FarmerDbContext(DbContextOptions<FarmerDbContext> options)
            : base(options)
        {
        }

        public DbSet<CropListing> CropListings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CropListing>()
                .Property(c => c.QuantityKg)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CropListing>()
                .Property(c => c.PricePerKg)
                .HasPrecision(18, 2);
        }
    }
}
