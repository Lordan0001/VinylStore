using AutoMapper;
using ProductService.Application.Dto;
using ProductService.Domain.Models;

namespace ProductService.Application
{
    public class MapProfiles : Profile
    {
        public MapProfiles()
        {
            // CreateMap<ProductDto,Product>().ReverseMap();
            CreateMap<ProductDto, Product>().ForMember(dest => dest.ProductId, opt => opt.Ignore());
            CreateMap<Product, ProductDto>();


        }
    }
}
