using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Productsvc.Models.Request
{
    public class UploadBlobRequest
    {
        [Required]
        public string ContainerName { get; set; }
        [Required]
        public string FileNameWithExtension { get; set; }
        [Required]
        public string FileCategory { get; set; }
        [Required]
        public IFormFile Attachment { get; set; }
    }
}
