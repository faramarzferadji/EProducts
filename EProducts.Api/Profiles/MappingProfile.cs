using AutoMapper;
using EProducts.Api.Models;
using EProducts.Api.Models.Dto;

namespace EProducts.Api.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Products, ProductDto>().ReverseMap();
        }
    }
}
