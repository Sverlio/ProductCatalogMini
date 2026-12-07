using AutoMapper;
using ProductCatalogMini.Services.DTOs.Products;
using ProductCatalogMini.ViewModels.Products;

namespace ProductCatalogMini.Mappings.Product
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<CreateProductViewModel, CreateProductDto>().ReverseMap();
        }
    }
}