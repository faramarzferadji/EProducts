using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order.Api.Data;
using Order.Api.Models.Dto;
using Order.Api.Services;
namespace Order.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IStripeService _stripeService;
        private readonly AppDbContext _context;
        private readonly ILogger<PaymentController> _logger;
        private ResponseDto _response;

        public PaymentController(IStripeService stripeService, AppDbContext context, ILogger<PaymentController> logger)
        {
            _stripeService = stripeService;
            _context = context;
            _logger = logger;
            _response = new ResponseDto();
        }

        // POST: api/Payment/CreateIntent
        [HttpPost("CreateIntent")]
        public async Task<ActionResult<ResponseDto>> CreatePaymentIntent([FromBody] StripePaymentRequestDto request)
        {
            try
            {
                // Validate order exists
                var order = await _context.OrderHeaders.FindAsync(request.OrderHeaderId);
                if (order == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Order not found";
                    return NotFound(_response);
                }

                // Verify amount matches order total
                if (Math.Abs(request.Amount - order.OrderTotal) > 0.01)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Amount mismatch with order total";
                    return BadRequest(_response);
                }

                // Create payment intent with Stripe
                var paymentResponse = await _stripeService.CreatePaymentIntent(request);

                if (paymentResponse.Success)
                {
                    // Update order with payment intent ID
                    order.PaymentIntentId = paymentResponse.PaymentIntentId;
                    order.PaymentStatus = "Processing";
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Payment intent created for Order {OrderId}: {PaymentIntentId}", 
                        order.OrderHeaderId, paymentResponse.PaymentIntentId);
                }

                _response.Result = paymentResponse;
                _response.Message = paymentResponse.Success ? "Payment intent created successfully" : paymentResponse.ErrorMessage ?? "Failed to create payment intent";
                _response.IsSuccess = paymentResponse.Success;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                _logger.LogError(ex, "Error creating payment intent for Order {OrderId}", request.OrderHeaderId);
            }

            return Ok(_response);
        }

        // POST: api/Payment/Confirm/{paymentIntentId}
        [HttpPost("Confirm/{paymentIntentId}")]
        public async Task<ActionResult<ResponseDto>> ConfirmPayment(string paymentIntentId)
        {
            try
            {
                // Find order by payment intent ID
                var order = await _context.OrderHeaders
                    .FirstOrDefaultAsync(o => o.PaymentIntentId == paymentIntentId);

                if (order == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Order not found for this payment";
                    return NotFound(_response);
                }

                // Confirm payment with Stripe
                var paymentResponse = await _stripeService.ConfirmPayment(paymentIntentId);

                if (paymentResponse.Success && paymentResponse.Status == "succeeded")
                {
                    // Update order payment status
                    order.PaymentStatus = "Completed";
                    order.PaymentDate = DateTime.UtcNow;
                    order.OrderStatus = "Processing"; // Move order to processing
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Payment confirmed for Order {OrderId}: {PaymentIntentId}", 
                        order.OrderHeaderId, paymentIntentId);
                }

                _response.Result = paymentResponse;
                _response.Message = paymentResponse.Success ? "Payment confirmed successfully" : paymentResponse.ErrorMessage ?? "Failed to confirm payment";
                _response.IsSuccess = paymentResponse.Success;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                _logger.LogError(ex, "Error confirming payment {PaymentIntentId}", paymentIntentId);
            }

            return Ok(_response);
        }

        // POST: api/Payment/Cancel/{paymentIntentId}
        [HttpPost("Cancel/{paymentIntentId}")]
        public async Task<ActionResult<ResponseDto>> CancelPayment(string paymentIntentId)
        {
            try
            {
                // Find order by payment intent ID
                var order = await _context.OrderHeaders
                    .FirstOrDefaultAsync(o => o.PaymentIntentId == paymentIntentId);

                if (order == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Order not found for this payment";
                    return NotFound(_response);
                }

                // Cancel payment with Stripe
                var paymentResponse = await _stripeService.CancelPayment(paymentIntentId);

                if (paymentResponse.Success)
                {
                    // Update order payment status
                    order.PaymentStatus = "Cancelled";
                    order.OrderStatus = "Cancelled";
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Payment cancelled for Order {OrderId}: {PaymentIntentId}", 
                        order.OrderHeaderId, paymentIntentId);
                }

                _response.Result = paymentResponse;
                _response.Message = paymentResponse.Success ? "Payment cancelled successfully" : paymentResponse.ErrorMessage ?? "Failed to cancel payment";
                _response.IsSuccess = paymentResponse.Success;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                _logger.LogError(ex, "Error cancelling payment {PaymentIntentId}", paymentIntentId);
            }

            return Ok(_response);
        }

        // GET: api/Payment/Status/{paymentIntentId}
        [HttpGet("Status/{paymentIntentId}")]
        public async Task<ActionResult<ResponseDto>> GetPaymentStatus(string paymentIntentId)
        {
            try
            {
                var status = await _stripeService.GetPaymentStatus(paymentIntentId);

                _response.Result = new { PaymentIntentId = paymentIntentId, Status = status };
                _response.Message = $"Payment status: {status}";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                _logger.LogError(ex, "Error getting payment status {PaymentIntentId}", paymentIntentId);
            }

            return Ok(_response);
        }

        // POST: api/Payment/Webhook
        [HttpPost("Webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            try
            {
                var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

                // Process Stripe webhook event
                // This is where you'd handle events like payment_intent.succeeded, payment_intent.payment_failed, etc.

                _logger.LogInformation("Stripe webhook received");

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Stripe webhook");
                return BadRequest();
            }
        }
    }
}
