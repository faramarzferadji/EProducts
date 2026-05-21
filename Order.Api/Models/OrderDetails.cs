using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Order.Api.Models
{
    public class OrderDetails
    {
        [Key]
        public int OrderDetailsId { get; set; }

        public int OrderHeaderId { get; set; }

        [ForeignKey("OrderHeaderId")]
        public OrderHeader OrderHeader { get; set; } = null!;

        // Product Information (stored at time of order)
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty;

        public string ProductImageUrl { get; set; } = string.Empty;

        public double ProductPrice { get; set; }  // Price at time of order

        public int Quantity { get; set; }

        public double TotalPrice { get; set; }  // ProductPrice * Quantity
    }
}
