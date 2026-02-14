using FluentValidation;

namespace Productsvc.Models.Request
{
    public class CreateContentRequestValidator : AbstractValidator<CreateContentRequest>
    {
        public CreateContentRequestValidator()
        {
            RuleFor(o => o.FileNameWithExtension).NotEmpty();
            RuleFor(o => o.Contents).NotEmpty();
        }
    }
}
