using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductCatalogData.Enums;
using ProductCatalogMini.Validation;

namespace ProductCatalogMini.ViewModels.Products
{
    public class CreateProductViewModel
    {
        [Required(ErrorMessage = "Името на продукта е задължително.")]
        [MaxLength(100, ErrorMessage = "Името не може да надвишава 100 символа.")]
        [Display(Name = "Име на продукт")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Марката е задължителна.")]
        [MaxLength(80, ErrorMessage = "Марката не може да надвишава 80 символа.")]
        [Display(Name = "Марка")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Цената е задължителна.")]
        [Range(0.01, 1000000, ErrorMessage = "Цената трябва да бъде положително число (поне 0.01).")]
        [Display(Name = "Цена (лв.)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Наличното количество е задължително.")]
        [Range(0, 1000000, ErrorMessage = "Количеството не може да бъде отрицателно.")]
        [Display(Name = "Налично количество")]
        public int StockQuantity { get; set; }

        [ValidStockStatus]
        [Display(Name = "Статус")]
        public ProductStatus Status { get; set; } = ProductStatus.InStock;

        [Required(ErrorMessage = "Изберете категория.")]
        [Range(1, int.MaxValue, ErrorMessage = "Изберете валидна категория.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        [Display(Name = "Доставчик (по избор)")]
        public int? SupplierId { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> Suppliers { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}