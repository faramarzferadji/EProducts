using Order.Api.Models.Dto;
using Stripe;

namespace Order.Api.Services
{
    public class StripeService : IStripeService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<StripeService> _logger;

        public StripeService(IConfiguration configuration, ILogger<StripeService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            // Set Stripe API key
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
        }

        public async Task<StripePaymentResponseDto> CreatePaymentIntent(StripePaymentRequestDto request)
        {
            try
            {
                var options = new PaymentIntentCreateOptions
                {
                    Amount = (long)(request.Amount * 100), // Convert to cents
                    Currency = request.Currency,
                    PaymentMethodTypes = new List<string> { "card" },
                    Description = request.Description ?? $"Order #{request.OrderHeaderId}",
                    ReceiptEmail = request.CustomerEmail,
                    Metadata = new Dictionary<string, string>
                    {
                        { "OrderHeaderId", request.OrderHeaderId.ToString() }
                    }
                };

                var service = new PaymentIntentService();
                var paymentIntent = await service.CreateAsync(options);

                _logger.LogInformation("Payment Intent created: {PaymentIntentId} for Order: {OrderId}", 
                    paymentIntent.Id, request.OrderHeaderId);

                return new StripePaymentResponseDto
                {
                    Success = true,
                    PaymentIntentId = paymentIntent.Id,
                    ClientSecret = paymentIntent.ClientSecret,
                    Status = paymentIntent.Status
                };
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe error creating payment intent for Order {OrderId}", request.OrderHeaderId);
                return new StripePaymentResponseDto
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment intent for Order {OrderId}", request.OrderHeaderId);
                return new StripePaymentResponseDto
                {
                    Success = false,
                    ErrorMessage = "An error occurred while processing payment"
                };
            }
        }

        public async Task<StripePaymentResponseDto> ConfirmPayment(string paymentIntentId)
        {
            try
            {
                var service = new PaymentIntentService();
                var paymentIntent = await service.ConfirmAsync(paymentIntentId);

                _logger.LogInformation("Payment Intent confirmed: {PaymentIntentId}, Status: {Status}", 
                    paymentIntent.Id, paymentIntent.Status);

                return new StripePaymentResponseDto
                {
                    Success = paymentIntent.Status == "succeeded",
                    PaymentIntentId = paymentIntent.Id,
                    Status = paymentIntent.Status
                };
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe error confirming payment: {PaymentIntentId}", paymentIntentId);
                return new StripePaymentResponseDto
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming payment: {PaymentIntentId}", paymentIntentId);
                return new StripePaymentResponseDto
                {
                    Success = false,
                    ErrorMessage = "An error occurred while confirming payment"
                };
            }
        }

        public async Task<StripePaymentResponseDto> CancelPayment(string paymentIntentId)
        {
            try
            {
                var service = new PaymentIntentService();
                var paymentIntent = await service.CancelAsync(paymentIntentId);

                _logger.LogInformation("Payment Intent cancelled: {PaymentIntentId}", paymentIntent.Id);

                return new StripePaymentResponseDto
                {
                    Success = true,
                    PaymentIntentId = paymentIntent.Id,
                    Status = paymentIntent.Status
                };
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe error cancelling payment: {PaymentIntentId}", paymentIntentId);
                return new StripePaymentResponseDto
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling payment: {PaymentIntentId}", paymentIntentId);
                return new StripePaymentResponseDto
                {
                    Success = false,
                    ErrorMessage = "An error occurred while cancelling payment"
                };
            }
        }

        public async Task<string> GetPaymentStatus(string paymentIntentId)
        {
            try
            {
                var service = new PaymentIntentService();
                var paymentIntent = await service.GetAsync(paymentIntentId);

                return paymentIntent.Status;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment status: {PaymentIntentId}", paymentIntentId);
                return "unknown";
            }
        }
    }
}
