using AutoMapper;
using ProductCatalogMini.Services.DTOs.Suppliers;
using ProductCatalogMini.ViewModels.Suppliers;

namespace ProductCatalogMini.Mappings
{
    public class SupplierMappingProfile : Profile
    {
        public SupplierMappingProfile()
        {
            CreateMap<CreateSupplierViewModel, CreateSupplierDto>();
        }
    }
}