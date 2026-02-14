using Productsvc.Models.Request;
using System.Threading.Tasks;

namespace Productsvc.Contracts
{
    public interface IBlobStorage
    {
        Task ConvertImage(ConvertBlobRequest request);
        Task ConvertVideo(ConvertBlobRequest request);
        Task CreateImageInBlob(CreateBlobRequest request);
        Task DeletFromTempBlob(CreateBlobRequest request);
    }
}
