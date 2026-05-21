using EProducts.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EProducts.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Products> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision for Price
            modelBuilder.Entity<Products>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // Seed initial data with static dates
            modelBuilder.Entity<Products>().HasData(
                new Products
                {
                    ProductId = 1,
                    Name = "Laptop Dell XPS 15",
                    Description = "High-performance laptop with Intel i7 processor, 16GB RAM, 512GB SSD",
                    Price = 1299.99,
                    ImageUrl = "https://via.placeholder.com/300"
                },
                new Products
                {
                    ProductId = 2,
                    Name = "iPhone 14 Pro",
                    Description = "Latest Apple smartphone with A16 chip, 256GB storage",
                    Price = 999.99,
                    ImageUrl = "https://via.placeholder.com/300"
                },
                new Products
                {
                    ProductId = 3,
                    Name = "Sony WH-1000XM5",
                    Description = "Premium noise-cancelling wireless headphones",
                    Price = 399.99,
                    ImageUrl = "https://via.placeholder.com/300"
                }
            );
        }
    }
}
