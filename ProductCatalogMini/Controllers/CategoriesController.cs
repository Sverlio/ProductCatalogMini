using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductCatalogMini.Services.DTOs.Categories;
using ProductCatalogMini.Services.Interfaces;
using ProductCatalogMini.ViewModels.Categories;

namespace ProductCatalogMini.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoryService categoryService, IMapper mapper)
        {
            _categoryService = categoryService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new CategoriesIndexViewModel
            {
                Categories = await _categoryService.GetAllAsync()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateCategoryViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                bool exists = await _categoryService.CategoryExistsAsync(model.Name);
                if (exists)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Категория с това име вече съществува.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = _mapper.Map<CreateCategoryDto>(model);
            await _categoryService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}