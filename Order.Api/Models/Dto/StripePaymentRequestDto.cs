namespace Order.Api.Models.Dto
{
    public class StripePaymentRequestDto
    {
        public int OrderHeaderId { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; } = "usd";
        public string? CustomerEmail { get; set; }
        public string? Description { get; set; }
    }
}
