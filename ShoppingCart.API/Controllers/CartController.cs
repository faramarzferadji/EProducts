using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCart.API.Data;
using ShoppingCart.API.Models;
using ShoppingCart.API.Models.Dto;
using ShoppingCart.API.Service.Iservice;
using System.Text.Json;

namespace ShoppingCart.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;
        private readonly IProductService _productService;
        private ResponseDto _response;

        public CartController(AppDbContext db, IMapper mapper, IProductService productService)
        {
            _db = db;
            _mapper = mapper;
            _productService = productService;
            _response = new ResponseDto();
        }

        // GET: api/Cart/{userId}
        [HttpGet("{userId}")]
        public async Task<ResponseDto> GetCart(string userId)
        {
            try
            {
                // Check if cart exists for user
                var cartHeader = await _db.CartHeaders.FirstOrDefaultAsync(u => u.UserId == userId);

                if (cartHeader == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = $"No cart found for user: {userId}";
                    return _response;
                }

                CartDto cart = new()
                {
                    CartHeader = _mapper.Map<CartHeaderDto>(cartHeader)
                };

                cart.CartDetails = _mapper.Map<IEnumerable<CartDetailsDto>>(
                    await _db.CartDetails.Where(u => u.CartHeaderId == cart.CartHeader.CartHeaderId).ToListAsync());

                // Populate product details from Product API
                if (cart.CartDetails != null && cart.CartDetails.Any())
                {
                    foreach (var item in cart.CartDetails)
                    {
                        var productResponse = await _productService.GetProductByIdAsync(item.ProductId);
                        if (productResponse?.IsSuccess == true && productResponse.Result != null)
                        {
                            item.Product = JsonSerializer.Deserialize<ProductDto>(
                                productResponse.Result.ToString()!,
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        }
                    }
                }

                _response.Result = cart;
                _response.Message = "Cart retrieved successfully";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        // GET: api/Cart/GetCartById/{cartHeaderId}
        [HttpGet("GetCartById/{cartHeaderId}")]
        public async Task<ResponseDto> GetCartById(int cartHeaderId)
        {
            try
            {
                // Check if cart exists
                var cartHeader = await _db.CartHeaders.FirstOrDefaultAsync(u => u.CartHeaderId == cartHeaderId);

                if (cartHeader == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = $"No cart found with ID: {cartHeaderId}";
                    return _response;
                }

                CartDto cart = new()
                {
                    CartHeader = _mapper.Map<CartHeaderDto>(cartHeader)
                };

                cart.CartDetails = _mapper.Map<IEnumerable<CartDetailsDto>>(
                    await _db.CartDetails.Where(u => u.CartHeaderId == cartHeaderId).ToListAsync());

                // Populate product details from Product API
                if (cart.CartDetails != null && cart.CartDetails.Any())
                {
                    foreach (var item in cart.CartDetails)
                    {
                        var productResponse = await _productService.GetProductByIdAsync(item.ProductId);
                        if (productResponse?.IsSuccess == true && productResponse.Result != null)
                        {
                            item.Product = JsonSerializer.Deserialize<ProductDto>(
                                productResponse.Result.ToString()!,
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        }
                    }
                }

                _response.Result = cart;
                _response.Message = "Cart retrieved successfully";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        // POST: api/Cart
        [HttpPost]
        public async Task<ResponseDto> CartUpsert([FromBody] CartDto cartDto)
        {
            try
            {
                // Validate input
                if (cartDto == null || cartDto.CartHeader == null || cartDto.CartDetails == null || !cartDto.CartDetails.Any())
                {
                    _response.IsSuccess = false;
                    _response.Message = "Invalid cart data";
                    return _response;
                }

                // Remove product data if sent (we only need ProductId)
                foreach (var detail in cartDto.CartDetails)
                {
                    detail.Product = null;
                    detail.CartHeader = null;
                }

                var cartHeaderFromDb = await _db.CartHeaders.AsNoTracking()
                    .FirstOrDefaultAsync(u => u.UserId == cartDto.CartHeader.UserId);

                if (cartHeaderFromDb == null)
                {
                    // Create cart header and cart details
                    CartHeader cartHeader = _mapper.Map<CartHeader>(cartDto.CartHeader);
                    _db.CartHeaders.Add(cartHeader);
                    await _db.SaveChangesAsync();

                    cartDto.CartDetails.First().CartHeaderId = cartHeader.CartHeaderId;
                    _db.CartDetails.Add(_mapper.Map<CartDetails>(cartDto.CartDetails.First()));
                    await _db.SaveChangesAsync();
                }
                else
                {
                    // Check if details have the same product
                    var cartDetailsFromDb = await _db.CartDetails.AsNoTracking().FirstOrDefaultAsync(
                        u => u.ProductId == cartDto.CartDetails.First().ProductId &&
                        u.CartHeaderId == cartHeaderFromDb.CartHeaderId);

                    if (cartDetailsFromDb == null)
                    {
                        // Create cart details
                        cartDto.CartDetails.First().CartHeaderId = cartHeaderFromDb.CartHeaderId;
                        _db.CartDetails.Add(_mapper.Map<CartDetails>(cartDto.CartDetails.First()));
                        await _db.SaveChangesAsync();
                    }
                    else
                    {
                        // Update count in cart details (REPLACE the count, don't add to it)
                        cartDto.CartDetails.First().CartHeaderId = cartDetailsFromDb.CartHeaderId;
                        cartDto.CartDetails.First().CartDetailsId = cartDetailsFromDb.CartDetailsId;
                        _db.CartDetails.Update(_mapper.Map<CartDetails>(cartDto.CartDetails.First()));
                        await _db.SaveChangesAsync();
                    }
                }

                _response.Result = cartDto;
                _response.Message = "Cart updated successfully";
            }
            catch (Exception ex)
            {
                _response.Message = ex.Message;
                _response.IsSuccess = false;
            }
            return _response;
        }

        // DELETE: api/Cart/{cartDetailsId}
        [HttpDelete("{cartDetailsId}")]
        public async Task<ResponseDto> RemoveCart(int cartDetailsId)
        {
            try
            {
                CartDetails cartDetails = await _db.CartDetails.FirstOrDefaultAsync(u => u.CartDetailsId == cartDetailsId);

                if (cartDetails == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Cart item not found";
                    return _response;
                }

                int totalCountOfCartItem = _db.CartDetails.Where(u => u.CartHeaderId == cartDetails.CartHeaderId).Count();
                _db.CartDetails.Remove(cartDetails);

                if (totalCountOfCartItem == 1)
                {
                    var cartHeaderToRemove = await _db.CartHeaders
                        .FirstOrDefaultAsync(u => u.CartHeaderId == cartDetails.CartHeaderId);

                    if (cartHeaderToRemove != null)
                    {
                        _db.CartHeaders.Remove(cartHeaderToRemove);
                    }
                }
                await _db.SaveChangesAsync();

                _response.Result = true;
                _response.Message = "Item removed from cart successfully";
            }
            catch (Exception ex)
            {
                _response.Message = ex.Message;
                _response.IsSuccess = false;
            }
            return _response;
        }

        // DELETE: api/Cart/Clear/{userId}
        [HttpDelete("Clear/{userId}")]
        public async Task<ResponseDto> ClearCart(string userId)
        {
            try
            {
                var cartHeader = await _db.CartHeaders
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cartHeader == null)
                {
                    _response.IsSuccess = true;
                    _response.Message = "Cart is already empty";
                    return _response;
                }

                // Remove all cart details for this cart header
                var cartDetails = await _db.CartDetails
                    .Where(cd => cd.CartHeaderId == cartHeader.CartHeaderId)
                    .ToListAsync();

                if (cartDetails != null && cartDetails.Any())
                {
                    _db.CartDetails.RemoveRange(cartDetails);
                }

                // Remove cart header
                _db.CartHeaders.Remove(cartHeader);
                await _db.SaveChangesAsync();

                _response.Result = true;
                _response.Message = "Cart cleared successfully";
            }
            catch (Exception ex)
            {
                _response.Message = ex.Message;
                _response.IsSuccess = false;
            }
            return _response;
        }
    }
}
