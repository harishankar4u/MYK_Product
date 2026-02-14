using Productsvc.Infrastructure.Helpers;
using FluentValidation;

namespace Productsvc.Models.Request
{
    /// <summary>
    /// CreateBlobRequestValidator
    /// </summary>
    public class CreateBlobRequestValidator : AbstractValidator<CreateBlobRequest>
    {
        /// <summary>
        /// CreateBlobRequestValidator
        /// </summary>
        public CreateBlobRequestValidator()
        {
            RuleFor(o => o.FileNameWithExtension).NotEmpty();
            RuleFor(o => o.FileCategory).NotEmpty();
            //RuleFor(o => o.filePathWithName).NotEmpty();
            RuleFor(o => o.Attachment).NotEmpty();
        }
    }
}
