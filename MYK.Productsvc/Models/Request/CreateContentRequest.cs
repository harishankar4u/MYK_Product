using System.ComponentModel.DataAnnotations;

namespace Productsvc.Models.Request
{
    /// <summary>
    /// CreateContentRequest
    /// </summary>
    public record CreateContentRequest
    {
        [Required]
        public string FileNameWithExtension { get; set; }
        [Required]
        public string Contents { get; set; }
    }
}
