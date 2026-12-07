using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductCatalogMini.Services.DTOs.Products;
using ProductCatalogMini.Services.Interfaces;
using ProductCatalogMini.ViewModels.Products;

namespace ProductCatalogMini.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductsController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateProductViewModel();
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.Name) && !string.IsNullOrWhiteSpace(model.Brand))
            {
                bool exists = await _productService.ProductExistsAsync(model.Name, model.Brand);
                if (exists)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Продукт с това име и тази марка вече съществува в каталога.");
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model);
                return View(model);
            }

            var dto = _mapper.Map<CreateProductDto>(model);
            await _productService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(CreateProductViewModel model)
        {
            var (categories, suppliers) = await _productService.GetDropdownDataAsync();

            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            });

            model.Suppliers = suppliers.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.CompanyName
            });
        }
    }
}