using System.ComponentModel.DataAnnotations;

namespace ProductCatalogMini.ViewModels.Categories
{
    public class CreateCategoryViewModel
    {
        [Required(ErrorMessage = "Името на категорията е задължително.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 100 символа.")]
        [Display(Name = "Име на категория")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Описанието не може да надвишава 500 символа.")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }
    }
}