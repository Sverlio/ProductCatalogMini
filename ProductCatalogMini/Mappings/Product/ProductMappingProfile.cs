using AutoMapper;
using ProductCatalogData.Entities;
using ProductCatalogMini.Services.DTOs.Products;
using ProductCatalogMini.ViewModels.Products;

namespace ProductCatalogMini.Mappings
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<CreateProductViewModel, CreateProductDto>().ReverseMap();
            CreateMap<EditProductViewModel, EditProductDto>().ReverseMap();
            CreateMap<Product, EditProductViewModel>();
            CreateMap<Product, ProductListDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier != null ? src.Supplier.CompanyName : null));
        }
    }
}