using System.ComponentModel.DataAnnotations;
using ProductCatalogData.Enums;
using ProductCatalogMini.ViewModels.Products;

namespace ProductCatalogMini.Validation
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ValidStockStatusAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (validationContext.ObjectInstance is CreateProductViewModel model && value is ProductStatus status)
            {
                if (status == ProductStatus.InStock && model.StockQuantity == 0)
                {
                    return new ValidationResult(
                        "Продукт със статус 'В наличност' трябва да има количество по-голямо от 0.",
                        new[] { nameof(CreateProductViewModel.Status) });
                }

                if (status == ProductStatus.OutOfStock && model.StockQuantity > 0)
                {
                    return new ValidationResult(
                        "Продукт със статус 'Изчерпан' трябва да има налично количество 0.",
                        new[] { nameof(CreateProductViewModel.Status) });
                }
            }

            return ValidationResult.Success;
        }
    }
}