using EProducts.Web.Models;

namespace EProducts.Web.Services
{
    public interface IProductService
    {
        Task<ResponseDTO?> GetAllProductsAsync();
        Task<ResponseDTO?> GetProductByIdAsync(int id);
        Task<ResponseDTO?> GetProductsByCategoryAsync(string category);
        Task<ResponseDTO?> CreateProductAsync(ProductDto productDto);
        Task<ResponseDTO?> UpdateProductAsync(int id, ProductDto productDto);
        Task<ResponseDTO?> DeleteProductAsync(int id);
    }
}
