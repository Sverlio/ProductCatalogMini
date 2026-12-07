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
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _productService.GetDetailsByIdAsync(id.Value);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateProductViewModel();
            await PopulateCreateDropdownsAsync(model);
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
                await PopulateCreateDropdownsAsync(model);
                return View(model);
            }

            var dto = _mapper.Map<CreateProductDto>(model);
            await _productService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _productService.GetByIdAsync(id.Value);
            if (product == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<EditProductViewModel>(product);
            await PopulateEditDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditProductViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(model.Name) && !string.IsNullOrWhiteSpace(model.Brand))
            {
                bool exists = await _productService.ProductExistsAsync(model.Name, model.Brand, model.Id);
                if (exists)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Друг продукт с това име и тази марка вече съществува в каталога.");
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateEditDropdownsAsync(model);
                return View(model);
            }

            if (!_productService.Exists(model.Id))
            {
                return NotFound();
            }

            var dto = _mapper.Map<EditProductDto>(model);
            await _productService.UpdateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _productService.GetDetailsByIdAsync(id.Value);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCreateDropdownsAsync(CreateProductViewModel model)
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

        private async Task PopulateEditDropdownsAsync(EditProductViewModel model)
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