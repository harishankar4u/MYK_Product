using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Productsvc.Models.Request
{
    /// <summary>
    /// CreateBlobRequest
    /// </summary>
    public record CreateBlobRequest
    {
        [Required]
        public string FileNameWithExtension { get; set; }
        [Required]
        public string FileCategory { get; set; }
        //public string filePathWithName { get; set; }
        public IFormFile Attachment { get; set; }
        public string FilePath { get; set; }
    }
}
