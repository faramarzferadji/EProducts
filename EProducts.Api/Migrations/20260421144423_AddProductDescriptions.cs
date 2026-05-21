using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EProducts.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddProductDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Force update ALL products with descriptions (regardless of current value)
            migrationBuilder.Sql("UPDATE Products SET Description = 'High-performance laptop with Intel i7 processor, 16GB RAM, 512GB SSD' WHERE ProductId = 1;");
            migrationBuilder.Sql("UPDATE Products SET Description = 'Latest Apple smartphone with A16 chip, 256GB storage' WHERE ProductId = 2;");
            migrationBuilder.Sql("UPDATE Products SET Description = 'Premium noise-cancelling wireless headphones' WHERE ProductId = 3;");

            // Update any other products without proper descriptions
            migrationBuilder.Sql(@"
                UPDATE Products 
                SET Description = 'Discover this amazing product - perfect for your needs! Contact us for more details.'
                WHERE ProductId > 3 AND (Description IS NULL OR Description = '' OR LTRIM(RTRIM(Description)) = '')
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
