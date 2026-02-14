using Productsvc.Infrastructure.Helpers;
using FluentValidation;

namespace Productsvc.Models.Request
{
    /// <summary>
    /// GetBlobRequestValidator
    /// </summary>
    public class GetBlobRequestValidator : AbstractValidator<GetBlobRequest>
    {
        /// <summary>
        /// GetBlobRequestValidator
        /// </summary>
        public GetBlobRequestValidator()
        {
            //RuleForEach(o => o.FileNameWithExtension).NotEmpty().FileExtension();
            RuleFor(o => o.FileCategory).NotEmpty();
        }
    }
}
