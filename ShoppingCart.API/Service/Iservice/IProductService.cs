using ShoppingCart.API.Models.Dto;

namespace ShoppingCart.API.Service.Iservice
{
    public interface IProductService
    {
        Task<ResponseDto?> GetProductByIdAsync(int productId);
    }
}
