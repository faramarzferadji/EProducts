using AutoMapper;
using ShoppingCart.API.Models;
using ShoppingCart.API.Models.Dto;

namespace ShoppingCart.API
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<CartHeader, CartHeaderDto>().ReverseMap();
            CreateMap<CartDetails, CartDetailsDto>().ReverseMap();
        }
    }
}
