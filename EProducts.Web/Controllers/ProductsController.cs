using EProducts.Web.Models;
using EProducts.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EProducts.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var response = await _productService.GetAllProductsAsync();

            if (response?.IsSuccess == true && response.Result != null)
            {
                var products = DeserializeResult<List<ProductDto>>(response.Result);
                return View(products ?? new List<ProductDto>());
            }

            TempData["Error"] = response?.Message ?? "Failed to retrieve products";
            return View(new List<ProductDto>());
        }

        // GET: Products/Details/5 (Customer View)
        public async Task<IActionResult> Details(int id)
        {
            var response = await _productService.GetProductByIdAsync(id);

            if (response?.IsSuccess == true && response.Result != null)
            {
                var product = DeserializeResult<ProductDto>(response.Result);
                if (product != null)
                {
                    return View(product);
                }
            }

            TempData["Error"] = response?.Message ?? "Product not found";
            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Access denied. Only administrators can create products.";
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDto productDto, IFormFile? imageFile)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Access denied. Only administrators can create products.";
                return RedirectToAction(nameof(Index));
            }

            // Ensure ProductId is null for new products
            productDto.ProductId = null;

            // Remove ModelState error for ImageUrl when uploading a file
            if (imageFile != null && imageFile.Length > 0)
            {
                ModelState.Remove("ImageUrl");
                _logger.LogInformation("File upload detected, removing ImageUrl validation");
            }

            // Remove ModelState error for Price if it exists (culture issue)
            ModelState.Remove("Price");

            // Manually parse Price with InvariantCulture to handle both comma and period
            if (Request.Form.ContainsKey("Price"))
            {
                var priceValue = Request.Form["Price"].ToString();
                if (double.TryParse(priceValue.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedPrice))
                {
                    productDto.Price = parsedPrice;
                }
                else
                {
                    ModelState.AddModelError("Price", "Invalid price value. Please use a valid number (e.g., 99.99 or 99,99)");
                    _logger.LogWarning("Failed to parse price value: {PriceValue}", priceValue);
                    return View(productDto);
                }
            }

            _logger.LogInformation("Create product called - Name: {Name}, Price: {Price}, ImageFile: {HasFile}, ImageUrl: {ImageUrl}",
                productDto.Name, productDto.Price, imageFile != null, productDto.ImageUrl);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model state invalid: {Errors}", 
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return View(productDto);
            }

            // Handle image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                _logger.LogInformation("Processing image upload: {FileName}, Size: {Size} bytes", 
                    imageFile.FileName, imageFile.Length);
                try
                {
                    var imageUrl = await SaveImageAsync(imageFile);
                    productDto.ImageUrl = imageUrl;
                    _logger.LogInformation("Image saved successfully: {ImageUrl}", imageUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error uploading image: {Message}", ex.Message);
                    TempData["Error"] = $"Failed to upload image: {ex.Message}";
                    return View(productDto);
                }
            }
            else
            {
                _logger.LogInformation("No image file uploaded. ImageUrl from form: {ImageUrl}", productDto.ImageUrl ?? "null");
            }

            var response = await _productService.CreateProductAsync(productDto);

            if (response?.IsSuccess == true)
            {
                _logger.LogInformation("Product created successfully");
                TempData["Success"] = response.Message ?? "Product created successfully";
                return RedirectToAction(nameof(Index));
            }

            _logger.LogError("Failed to create product: {Message}", response?.Message ?? "Unknown error");
            TempData["Error"] = response?.Message ?? "Failed to create product";
            return View(productDto);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Access denied. Only administrators can edit products.";
                return RedirectToAction(nameof(Index));
            }

            var response = await _productService.GetProductByIdAsync(id);

            if (response?.IsSuccess == true && response.Result != null)
            {
                var product = DeserializeResult<ProductDto>(response.Result);
                if (product != null)
                {
                    return View(product);
                }
            }

            TempData["Error"] = response?.Message ?? "Product not found";
            return RedirectToAction(nameof(Index));
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductDto productDto, IFormFile? imageFile)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Access denied. Only administrators can edit products.";
                return RedirectToAction(nameof(Index));
            }

            // Remove ModelState error for ImageUrl when uploading a file
            if (imageFile != null && imageFile.Length > 0)
            {
                ModelState.Remove("ImageUrl");
                _logger.LogInformation("File upload detected during edit, removing ImageUrl validation");
            }

            // Remove ModelState error for Price if it exists (culture issue)
            ModelState.Remove("Price");

            // Manually parse Price with InvariantCulture to handle both comma and period
            if (Request.Form.ContainsKey("Price"))
            {
                var priceValue = Request.Form["Price"].ToString();
                if (double.TryParse(priceValue.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double parsedPrice))
                {
                    productDto.Price = parsedPrice;
                }
                else
                {
                    ModelState.AddModelError("Price", "Invalid price value. Please use a valid number (e.g., 99.99 or 99,99)");
                    _logger.LogWarning("Failed to parse price value: {PriceValue}", priceValue);
                    return View(productDto);
                }
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model state invalid during edit: {Errors}", 
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return View(productDto);
            }

            // Handle image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var imageUrl = await SaveImageAsync(imageFile);
                    productDto.ImageUrl = imageUrl;
                    _logger.LogInformation("New image uploaded during edit: {ImageUrl}", imageUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error uploading image");
                    TempData["Error"] = "Failed to upload image. Please try again.";
                    return View(productDto);
                }
            }

            var response = await _productService.UpdateProductAsync(id, productDto);

            if (response?.IsSuccess == true)
            {
                TempData["Success"] = response.Message ?? "Product updated successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = response?.Message ?? "Failed to update product";
            return View(productDto);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Access denied. Only administrators can delete products.";
                return RedirectToAction(nameof(Index));
            }

            var response = await _productService.GetProductByIdAsync(id);

            if (response?.IsSuccess == true && response.Result != null)
            {
                var product = DeserializeResult<ProductDto>(response.Result);
                if (product != null)
                {
                    return View(product);
                }
            }

            TempData["Error"] = response?.Message ?? "Product not found";
            return RedirectToAction(nameof(Index));
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Access denied. Only administrators can delete products.";
                return RedirectToAction(nameof(Index));
            }

            var response = await _productService.DeleteProductAsync(id);

            if (response?.IsSuccess == true)
            {
                TempData["Success"] = response.Message ?? "Product deleted successfully";
            }
            else
            {
                TempData["Error"] = response?.Message ?? "Failed to delete product";
            }

            return RedirectToAction(nameof(Index));
        }

        // Helper method to save uploaded images
        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            // Validate file
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                throw new InvalidOperationException("Invalid file type. Only JPG, PNG, GIF, and WebP images are allowed.");
            }

            if (imageFile.Length > 5 * 1024 * 1024) // 5MB limit
            {
                throw new InvalidOperationException("File size must be less than 5MB.");
            }

            // Create unique filename
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");

            // Create directory if it doesn't exist
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            // Return relative URL path
            return $"/images/products/{uniqueFileName}";
        }

        // Helper method to deserialize ResponseDTO Result
        private T? DeserializeResult<T>(object? result) where T : class
        {
            if (result == null)
                return null;

            try
            {
                // Handle JsonElement from deserialization
                if (result is JsonElement jsonElement)
                {
                    return JsonSerializer.Deserialize<T>(
                        jsonElement.GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                else
                {
                    // Fallback: serialize then deserialize
                    var json = JsonSerializer.Serialize(result);
                    return JsonSerializer.Deserialize<T>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deserializing result to type {TypeName}", typeof(T).Name);
                return null;
            }
        }
    }
}
