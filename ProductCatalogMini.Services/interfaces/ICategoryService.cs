using ProductCatalogMini.Services.DTOs.Categories;

namespace ProductCatalogMini.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryListDto>> GetAllAsync();
        Task<bool> CategoryExistsAsync(string name);
        Task CreateAsync(CreateCategoryDto dto);
    }
}