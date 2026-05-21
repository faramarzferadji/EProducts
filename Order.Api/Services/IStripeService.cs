using Order.Api.Models.Dto;

namespace Order.Api.Services
{
    public interface IStripeService
    {
        Task<StripePaymentResponseDto> CreatePaymentIntent(StripePaymentRequestDto request);
        Task<StripePaymentResponseDto> ConfirmPayment(string paymentIntentId);
        Task<StripePaymentResponseDto> CancelPayment(string paymentIntentId);
        Task<string> GetPaymentStatus(string paymentIntentId);
    }
}
