using Microsoft.EntityFrameworkCore;
using AgriConnect.Models;

namespace AgriConnect.Data
{
    public class AgriConnectDbContext : DbContext
    {
        public AgriConnectDbContext(DbContextOptions<AgriConnectDbContext> options) : base(options) { }

        public DbSet<SupplyRequest> SupplyRequests { get; set; }
        public DbSet<CropListing> CropListings { get; set; }
        public DbSet<SupplierQuotation> SupplierQuotations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fix decimal precision warnings for SQL Server
            modelBuilder.Entity<CropListing>()
                .Property(c => c.QuantityKg).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<CropListing>()
                .Property(c => c.PricePerKg).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<CropListing>()
                .Property(c => c.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");

            modelBuilder.Entity<SupplierQuotation>()
                .Property(s => s.QuotedPrice).HasColumnType("decimal(18,2)");
        }
    }
}