using ApiProject.WebApi.Entities;
using FluentValidation;

namespace ApiProject.WebApi.ValidationRules
{
    public class ProductValidator:AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Lütfen ürün adı girin");
            RuleFor(x => x.ProductName).MinimumLength(2).WithMessage("LÜtfen en az 2 karakter girin");
            RuleFor(x => x.ProductName).MaximumLength(50).WithMessage("LÜtfen en fazla 50 karakter girin");

            RuleFor(x => x.ProductPrice).NotEmpty().WithMessage("Lütfen ürün fiyatı girin").GreaterThan(0).WithMessage("Ürün fiyatı negatif olamaz").LessThan(1000).WithMessage("Ürün fiyatı çok yüksek");

            RuleFor(x => x.ProductDescription).NotEmpty().WithMessage("Lütfen ürün açıklaması girin");
            
        }
    }
}
