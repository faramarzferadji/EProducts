namespace EProducts.Web.Models
{
    public class OrderHeaderDto
    {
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
        public DateTime OrderDate { get; set; }
        public double OrderTotal { get; set; }
        public double Subtotal { get; set; }
        public double Tax { get; set; }
        public double ShippingCost { get; set; }

        // Payment Information
        public string PaymentMethod { get; set; } = string.Empty;
        public string? PaymentIntentId { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }

        // Order Status
        public string OrderStatus { get; set; } = string.Empty;
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }

        // Notes
        public string? OrderNotes { get; set; }
        public string? CancellationReason { get; set; }

        // Navigation Property
        public IEnumerable<OrderDetailsDto>? OrderDetails { get; set; }

        //public static implicit operator OrderHeaderDto(OrderHeaderDto v)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
