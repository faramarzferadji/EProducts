using Microsoft.EntityFrameworkCore;
using Order.Api.Models;

namespace Order.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<OrderBatchFile> OrderBatchFiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure OrderHeader
            modelBuilder.Entity<OrderHeader>(entity =>
            {
                entity.HasKey(e => e.OrderHeaderId);

                entity.Property(e => e.UserId).IsRequired().HasMaxLength(256);
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(256);
                entity.Property(e => e.UserEmail).IsRequired().HasMaxLength(256);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(256);
                entity.Property(e => e.Phone).IsRequired().HasMaxLength(50);
                entity.Property(e => e.AddressLine1).IsRequired().HasMaxLength(500);
                entity.Property(e => e.AddressLine2).HasMaxLength(500);
                entity.Property(e => e.City).IsRequired().HasMaxLength(100);
                entity.Property(e => e.State).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ZipCode).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Country).IsRequired().HasMaxLength(100);

                entity.Property(e => e.OrderTotal).HasPrecision(18, 2);
                entity.Property(e => e.Subtotal).HasPrecision(18, 2);
                entity.Property(e => e.Tax).HasPrecision(18, 2);
                entity.Property(e => e.ShippingCost).HasPrecision(18, 2);

                entity.Property(e => e.PaymentMethod).HasMaxLength(50);
                entity.Property(e => e.PaymentIntentId).HasMaxLength(255);
                entity.Property(e => e.PaymentStatus).HasMaxLength(50);
                entity.Property(e => e.OrderStatus).HasMaxLength(50);

                entity.Property(e => e.OrderNotes).HasMaxLength(1000);
                entity.Property(e => e.CancellationReason).HasMaxLength(500);

                // Configure relationship
                entity.HasMany(e => e.OrderDetails)
                      .WithOne(e => e.OrderHeader)
                      .HasForeignKey(e => e.OrderHeaderId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Create index on UserId for faster queries
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.OrderStatus);
                entity.HasIndex(e => e.PaymentStatus);
            });

            // Configure OrderDetails
            modelBuilder.Entity<OrderDetails>(entity =>
            {
                entity.HasKey(e => e.OrderDetailsId);

                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(256);
                entity.Property(e => e.ProductDescription).HasMaxLength(1000);
                entity.Property(e => e.ProductImageUrl).HasMaxLength(500);
                entity.Property(e => e.ProductPrice).HasPrecision(18, 2);
                entity.Property(e => e.TotalPrice).HasPrecision(18, 2);

                // Create index on ProductId
                entity.HasIndex(e => e.ProductId);
            });
        }
    }
}
