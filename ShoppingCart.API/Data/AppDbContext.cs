using Microsoft.EntityFrameworkCore;
using ShoppingCart.API.Models;

namespace ShoppingCart.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CartHeader> CartHeaders { get; set; }
        public DbSet<CartDetails> CartDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure CartHeader
            modelBuilder.Entity<CartHeader>()
                .HasKey(c => c.CartHeaderId);

            // Configure CartDetails
            modelBuilder.Entity<CartDetails>()
                .HasKey(c => c.CartDetailsId);

            // Configure relationship between CartHeader and CartDetails
            modelBuilder.Entity<CartDetails>()
                .HasOne(cd => cd.CartHeader)
                .WithMany()
                .HasForeignKey(cd => cd.CartHeaderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
