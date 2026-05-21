namespace EProducts.Web.Models
{
    public class CheckoutDto
    {
        // User Information
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        // Delivery Information
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        // Cart Information
        public CartDto? Cart { get; set; }

        // Order Summary
        public double Subtotal { get; set; }
        public double ShippingCost { get; set; }
        public double Tax { get; set; }
        public double Total { get; set; }

        // Payment Information (for future use)
        public string PaymentMethod { get; set; } = "Cash on Delivery";
        public string? CardNumber { get; set; }
        public string? CardHolderName { get; set; }
        public string? ExpiryDate { get; set; }
        public string? CVV { get; set; }

        // Order Notes
        public string? OrderNotes { get; set; }
    }
}
