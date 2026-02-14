using FluentValidation;
using Productsvc.Models.Request;
namespace Productsvc.Models
{
    public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
    {
        public UpdateProductRequestValidator()
        {
            RuleFor(o => o.ProductId).NotNull();
            RuleFor(o => o.SKU).NotNull();
            RuleFor(o => o.Country).NotNull();
            RuleFor(o => o.Title).NotNull();
            RuleFor(o => o.Description).NotNull();
            RuleFor(o => o.Category).NotNull();
            RuleFor(o => o.Fact).NotNull();
            RuleFor(o => o.Gender).NotNull();
            RuleFor(o => o.Address).NotNull();
            RuleFor(o => o.Price).NotNull();
            RuleForEach(o => o.ProductAttributes).SetValidator(new ProductAttributeValidator());
            RuleFor(o => o.Delivery).NotNull();

        }
    }
}

