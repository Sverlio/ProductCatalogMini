using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductCatalogMini.Services.DTOs.Suppliers;
using ProductCatalogMini.Services.Interfaces;
using ProductCatalogMini.ViewModels.Suppliers;

namespace ProductCatalogMini.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly ISupplierService _supplierService;
        private readonly IMapper _mapper;

        public SuppliersController(ISupplierService supplierService, IMapper mapper)
        {
            _supplierService = supplierService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new SuppliersIndexViewModel
            {
                Suppliers = await _supplierService.GetAllAsync()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateSupplierViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSupplierViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.CompanyName))
            {
                bool exists = await _supplierService.SupplierExistsAsync(model.CompanyName);
                if (exists)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Доставчик с това име на фирма вече съществува.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = _mapper.Map<CreateSupplierDto>(model);
            await _supplierService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}