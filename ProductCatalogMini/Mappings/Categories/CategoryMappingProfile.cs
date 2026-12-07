using AutoMapper;
using ProductCatalogMini.Services.DTOs.Categories;
using ProductCatalogMini.ViewModels.Categories;

namespace ProductCatalogMini.Mappings
{
    public class CategoryMappingProfile : Profile
    {
        public CategoryMappingProfile()
        {
            CreateMap<CreateCategoryViewModel, CreateCategoryDto>();
        }
    }
}