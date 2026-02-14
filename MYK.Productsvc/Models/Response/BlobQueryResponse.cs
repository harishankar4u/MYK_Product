using MYK.Cqrs;

namespace Productsvc.Models.Response
{
    public record BlobQueryResponse
    {
        public string FileNameWithExtension { get; set; }
        public string FileCategory { get; set; }
        public string URI { get; set; }
        public string ThumbnailURI { get; set; }
    }
}
