using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Productsvc.Models.Request
{
    /// <summary>
    /// GetBlobRequest
    /// </summary>
    public record GetBlobRequest
    {
        /// <summary>
        /// FileNameWithExtension
        /// </summary>
        public List<string> FileNameWithExtension { get; set; }
        /// <summary>
        /// FileCategory
        /// </summary>
        public string FileCategory { get; set; }
    }
    public record ConvertBlobRequest
    {
        public string FileNameWithExtension { get; set; }
        public string FileCategory { get; set; }
    }
}
