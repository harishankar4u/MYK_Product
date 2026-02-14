using FluentValidation;
namespace Productsvc.Models
{
    public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductRequestValidator()
        {
            RuleFor(o=>o.SellerId).NotNull();
            RuleFor(o => o.ProductId).NotNull();
            RuleFor(o => o.SKU).NotNull();
            RuleFor(o => o.Title).NotNull();
            RuleFor(o => o.Description).NotNull();
            RuleFor(o => o.Category).NotNull();
            RuleFor(o => o.Fact).NotNull();
            RuleFor(o => o.Gender).NotNull();
            RuleFor(o => o.Address).NotNull();
            RuleFor(o => o.Price).GreaterThanOrEqualTo(0);
            RuleFor(o => o.SellingPrice).GreaterThanOrEqualTo(0);
            RuleForEach(o => o.ProductAttributes).SetValidator(new ProductAttributeValidator());
            RuleFor(o => o.Delivery).NotNull();

        }
    }
}

