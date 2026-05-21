using AutoMapper;
using EProducts.Api.Data;
using EProducts.Api.Models;
using EProducts.Api.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EProducts.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ResponseDTO _response;

        public ProductsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            _response = new ResponseDTO();
        }

        /// <summary>
        /// Get all products
        /// </summary>
        /// <returns>List of all products</returns>
        [HttpGet]
        public async Task<ActionResult<ResponseDTO>> GetAllProducts()
        {
            try
            {
                var products = await _context.Products.ToListAsync();
                _response.Result = _mapper.Map<List<ProductDto>>(products);
                _response.Message = $"Retrieved {products.Count} products";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return Ok(_response);
        }

        /// <summary>
        /// Get product by ID
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <returns>Product details</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDTO>> GetProductById(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);

                if (product == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Product not found";
                    return NotFound(_response);
                }

                _response.Result = _mapper.Map<ProductDto>(product);
                _response.Message = "Product retrieved successfully";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return Ok(_response);
        }

        /// <summary>
        /// Get products by category
        /// </summary>
        /// <param name="category">Category name</param>
        /// <returns>List of products in the category</returns>
        [HttpGet("category/{category}")]
        public async Task<ActionResult<ResponseDTO>> GetProductsByCategory(string category)
        {
            try
            {
                var products = await _context.Products.ToListAsync();

                _response.Result = _mapper.Map<List<ProductDto>>(products);
                _response.Message = $"Retrieved {products.Count} products in category '{category}'";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return Ok(_response);
        }

        /// <summary>
        /// Create a new product
        /// </summary>
        /// <param name="productDto">Product details</param>
        /// <returns>Created product</returns>
        [HttpPost]
        public async Task<ActionResult<ResponseDTO>> CreateProduct([FromBody] ProductDto productDto)
        {
            try
            {
                // Ensure ProductId is null for creation
                productDto.ProductId = null;

                if (!ModelState.IsValid)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Invalid data";
                    _response.Result = ModelState;
                    return BadRequest(_response);
                }

                var product = _mapper.Map<Products>(productDto);

                await _context.Products.AddAsync(product);
                await _context.SaveChangesAsync();

                _response.Result = _mapper.Map<ProductDto>(product);
                _response.Message = "Product created successfully";

                return CreatedAtAction(nameof(GetProductById), new { id = product.ProductId }, _response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(500, _response);
            }
        }

        /// <summary>
        /// Update an existing product
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <param name="productDto">Updated product details</param>
        /// <returns>Updated product</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDTO>> UpdateProduct(int id, [FromBody] ProductDto productDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Invalid data";
                    _response.Result = ModelState;
                    return BadRequest(_response);
                }

                var existingProduct = await _context.Products.FindAsync(id);

                if (existingProduct == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Product not found";
                    return NotFound(_response);
                }

                _mapper.Map(productDto, existingProduct);
                existingProduct.ProductId = id; // Ensure ID doesn't change

                _context.Products.Update(existingProduct);
                await _context.SaveChangesAsync();

                _response.Result = _mapper.Map<ProductDto>(existingProduct);
                _response.Message = "Product updated successfully";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(500, _response);
            }

            return Ok(_response);
        }

        /// <summary>
        /// Delete a product
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDTO>> DeleteProduct(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);

                if (product == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Product not found";
                    return NotFound(_response);
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                _response.Message = "Product deleted successfully";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
                return StatusCode(500, _response);
            }

            return Ok(_response);
        }
    }
}
