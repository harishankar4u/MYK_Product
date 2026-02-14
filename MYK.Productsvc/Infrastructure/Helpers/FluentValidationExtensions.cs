using FluentValidation;
using System.IO;

namespace Productsvc.Infrastructure.Helpers
{
    /// <summary>
    /// FluentValidationExtensions
    /// </summary>
    public static class FluentValidationExtensions
    {
        /// <summary>
        /// FileExtension
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ruleBuilder"></param>
        /// <returns></returns>
        public static IRuleBuilderOptions<T, string> FileExtension<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            // check for acceptable format - webp
            return ruleBuilder
                       .MinimumLength(4)
                       .Must(val => Path.GetExtension(val).ToLower()==".webp")
                       .WithMessage("{PropertyName} is Expected File extension 'webp' is missing."); ;
        }
    }
}
