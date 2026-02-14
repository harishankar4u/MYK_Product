using System.Threading.Tasks;

namespace Productsvc.Contracts
{
    using Azure.Storage.Blobs.Models;
    using Models.Request;
    using Models.Response;
    using Productsvc.Models;
    using System.Collections.Generic;

    /// <summary>
    /// IBlobManager
    /// </summary>
    public interface IBlobManager
    {
        Task<BlobContentInfo> CreateAsync(CreateBlobRequest blobrequest);
        Task<BlobContentInfo> UploadAsync(UploadBlobRequest blobrequest);
        Task<BlobContentInfo> CreateContentsAsync(CreateContentRequest contentrequest);
        Task<bool> DeleteAsync(DeleteBlobRequest request);
        Task<IEnumerable<BlobQueryResponse>> GetByIdAsync(GetBlobRequest request);
        Task<BlobQueryResponse> GetAsync(string directory,string fileNameWithextension, int minutes);
        Task<(string sasURI, string sasToken)> GenerateSASURL(string blobName, int minutes, SASResourceLevel sASResourceLevel);
    }
}
