
using FluentValidation;
using Productsvc.Data.Entity;

namespace Productsvc.Models
{
    public class ProductAttributeValidator : AbstractValidator<ProductAttribute>
    {
        public ProductAttributeValidator()
        {
            RuleFor(o => o.A_Key).NotNull();
            RuleFor(o => o.A_Value).NotNull();
           
        }
    }
}

