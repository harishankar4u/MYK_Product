using Productsvc.Infrastructure.Helpers;
using FluentValidation;

namespace Productsvc.Models.Request
{
    public class DeleteBlobRequestValidator : AbstractValidator<DeleteBlobRequest>
    {
        public DeleteBlobRequestValidator()
        {
            RuleFor(o => o.FileNameWithExtension).NotEmpty().FileExtension();
            RuleFor(o => o.FileCategory).NotEmpty();
        }
    }
}
