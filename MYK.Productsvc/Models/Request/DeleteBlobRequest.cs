namespace Productsvc.Models.Request
{
    /// <summary>
    /// DeleteBlobRequest
    /// </summary>
    public record DeleteBlobRequest
    {
        public string FileCategory { get; set; }
        public string FileNameWithExtension { get; set; }
    }
}
