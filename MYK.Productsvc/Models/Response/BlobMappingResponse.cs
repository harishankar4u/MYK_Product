using System.Collections.Generic;

namespace Productsvc.Models.Response
{
    public record BlobMappingResponse
    {
        public IEnumerable<Result> result { get; set; }
    }
    public record Result
    {
        public string m_BlobStorageId { get; set; }
    }
}
