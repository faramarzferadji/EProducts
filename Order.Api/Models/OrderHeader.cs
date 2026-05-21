using System.ComponentModel.DataAnnotations;

namespace Order.Api.Models
{
    public class OrderHeader
    {
        [Key]
        public int OrderHeaderId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string UserEmail { get; set; } = string.Empty;

        // Delivery Information
        public string FullName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string AddressLine1 { get; set; } = string.Empty;

        public string? AddressLine2 { get; set; }

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string ZipCode { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        // Order Information
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public double OrderTotal { get; set; }

        public double Subtotal { get; set; }

        public double Tax { get; set; }

        public double ShippingCost { get; set; }

        // Payment Information
        public string PaymentMethod { get; set; } = string.Empty;

        public string? PaymentIntentId { get; set; }  // Stripe Payment Intent ID

        public string? PaymentStatus { get; set; } = "Pending";  // Pending, Completed, Failed, Refunded

        public DateTime? PaymentDate { get; set; }

        // Order Status
        public string OrderStatus { get; set; } = "Pending";  // Pending, Processing, Shipped, Delivered, Cancelled

        public DateTime? ShippedDate { get; set; }

        public DateTime? DeliveredDate { get; set; }

        // Notes
        public string? OrderNotes { get; set; }

        public string? CancellationReason { get; set; }

        // Batch association
        public int? BatchFileId { get; set; }

        // Navigation Property
        public ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
    }
}
