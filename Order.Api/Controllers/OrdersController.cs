using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order.Api.Data;
using Order.Api.Models;
using Order.Api.Models.Dto;

namespace Order.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(AppDbContext context, IMapper mapper, ILogger<OrdersController> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<ResponseDto>> GetAllOrders()
        {
            try
            {
                var orders = await _context.OrderHeaders
                    .Include(o => o.OrderDetails)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();

                var orderDtos = _mapper.Map<List<OrderHeaderDto>>(orders);

                return Ok(new ResponseDto
                {
                    IsSuccess = true,
                    Result = orderDtos,
                    Message = $"Retrieved {orderDtos.Count} orders"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all orders");
                return StatusCode(500, new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving orders: {ex.Message}"
                });
            }
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto>> GetOrderById(int id)
        {
            try
            {
                var order = await _context.OrderHeaders
                    .Include(o => o.OrderDetails)
                    .FirstOrDefaultAsync(o => o.OrderHeaderId == id);

                if (order == null)
                {
                    return NotFound(new ResponseDto
                    {
                        IsSuccess = false,
                        Message = $"Order {id} not found"
                    });
                }

                var orderDto = _mapper.Map<OrderHeaderDto>(order);

                return Ok(new ResponseDto
                {
                    IsSuccess = true,
                    Result = orderDto,
                    Message = "Order retrieved successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order {OrderId}", id);
                return StatusCode(500, new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving order: {ex.Message}"
                });
            }
        }

        // GET: api/Orders/User/{userId}
        [HttpGet("User/{userId}")]
        public async Task<ActionResult<ResponseDto>> GetOrdersByUserId(string userId)
        {
            try
            {
                var orders = await _context.OrderHeaders
                    .Include(o => o.OrderDetails)
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();

                var orderDtos = _mapper.Map<List<OrderHeaderDto>>(orders);

                return Ok(new ResponseDto
                {
                    IsSuccess = true,
                    Result = orderDtos,
                    Message = $"Retrieved {orderDtos.Count} orders"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders for user {UserId}", userId);
                return StatusCode(500, new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error retrieving orders: {ex.Message}"
                });
            }
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<ResponseDto>> CreateOrder([FromBody] OrderHeaderDto orderDto)
        {
            try
            {
                if (orderDto == null)
                {
                    return BadRequest(new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Invalid order data"
                    });
                }

                if (orderDto.OrderDetails == null || !orderDto.OrderDetails.Any())
                {
                    return BadRequest(new ResponseDto
                    {
                        IsSuccess = false,
                        Message = "Order must have at least one order detail."
                    });
                }


                var orderHeader = _mapper.Map<OrderHeader>(orderDto);

                // Set initial status based on payment method
                if (!string.IsNullOrEmpty(orderDto.PaymentMethod) && orderDto.PaymentMethod.ToLower() == "cash")
                {
                    orderHeader.PaymentStatus = "Completed";
                    orderHeader.OrderStatus = "Processing";
                    orderHeader.PaymentDate = DateTime.UtcNow;
                }
                else
                {
                    orderHeader.OrderStatus = "Pending";
                    orderHeader.PaymentStatus = "Pending";
                }
                orderHeader.OrderDate = DateTime.UtcNow;

                // Calculate totals
                orderHeader.Subtotal = orderHeader.OrderDetails.Sum(d => d.TotalPrice);
                orderHeader.Tax = orderHeader.Subtotal * 0.10; // 10% tax
                orderHeader.OrderTotal = orderHeader.Subtotal + orderHeader.Tax + orderHeader.ShippingCost;

                _context.OrderHeaders.Add(orderHeader);
                await _context.SaveChangesAsync();

                var createdOrderDto = _mapper.Map<OrderHeaderDto>(orderHeader);

                _logger.LogInformation("Order created: {OrderId} for user {UserId}", orderHeader.OrderHeaderId, orderHeader.UserId);

                return CreatedAtAction(nameof(GetOrderById), new { id = orderHeader.OrderHeaderId }, new ResponseDto
                {
                    IsSuccess = true,
                    Result = createdOrderDto,
                    Message = "Order created successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order. Payload: {@orderDto}", orderDto);
                return StatusCode(500, new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error creating order: {ex.Message}"
                });
            }
        }

        // PUT: api/Orders/{orderId}/Status
        [HttpPut("{orderId}/Status")]
        public async Task<ActionResult<ResponseDto>> UpdateOrderStatus(int orderId, [FromBody] string orderStatus)
        {
            try
            {
                var order = await _context.OrderHeaders.FindAsync(orderId);

                if (order == null)
                {
                    return NotFound(new ResponseDto
                    {
                        IsSuccess = false,
                        Message = $"Order {orderId} not found"
                    });
                }

                order.OrderStatus = orderStatus;

                // Set dates based on status
                if (orderStatus == "Shipped" && order.ShippedDate == null)
                {
                    order.ShippedDate = DateTime.UtcNow;
                }
                else if (orderStatus == "Delivered" && order.DeliveredDate == null)
                {
                    order.DeliveredDate = DateTime.UtcNow;
                }

                _context.OrderHeaders.Update(order);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Order {OrderId} status updated to {Status}", orderId, orderStatus);

                return Ok(new ResponseDto
                {
                    IsSuccess = true,
                    Result = _mapper.Map<OrderHeaderDto>(order),
                    Message = $"Order status updated to {orderStatus}"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId} status", orderId);
                return StatusCode(500, new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error updating order status: {ex.Message}"
                });
            }
        }

        // PUT: api/Orders/{orderId}/PaymentStatus
        [HttpPut("{orderId}/PaymentStatus")]
        public async Task<ActionResult<ResponseDto>> UpdatePaymentStatus(int orderId, [FromBody] string paymentStatus)
        {
            try
            {
                var order = await _context.OrderHeaders.FindAsync(orderId);

                if (order == null)
                {
                    return NotFound(new ResponseDto
                    {
                        IsSuccess = false,
                        Message = $"Order {orderId} not found"
                    });
                }

                order.PaymentStatus = paymentStatus;

                // Set payment date if completed
                if (paymentStatus == "Completed" && order.PaymentDate == null)
                {
                    order.PaymentDate = DateTime.UtcNow;

                    // If payment is completed, update order status to Processing
                    if (order.OrderStatus == "Pending")
                    {
                        order.OrderStatus = "Processing";
                    }
                }

                _context.OrderHeaders.Update(order);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Order {OrderId} payment status updated to {Status}", orderId, paymentStatus);

                return Ok(new ResponseDto
                {
                    IsSuccess = true,
                    Result = _mapper.Map<OrderHeaderDto>(order),
                    Message = $"Payment status updated to {paymentStatus}"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId} payment status", orderId);
                return StatusCode(500, new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error updating payment status: {ex.Message}"
                });
            }
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto>> DeleteOrder(int id)
        {
            try
            {
                var order = await _context.OrderHeaders
                    .Include(o => o.OrderDetails)
                    .FirstOrDefaultAsync(o => o.OrderHeaderId == id);

                if (order == null)
                {
                    return NotFound(new ResponseDto
                    {
                        IsSuccess = false,
                        Message = $"Order {id} not found"
                    });
                }

                _context.OrderHeaders.Remove(order);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Order {OrderId} deleted", id);

                return Ok(new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Order deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order {OrderId}", id);
                return StatusCode(500, new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error deleting order: {ex.Message}"
                });
            }
        }
    }
}
