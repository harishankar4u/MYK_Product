using System.Threading.Tasks;

namespace Productsvc.Contracts
{
    public interface IProductGenService
    {
        Task<string> GetProductImages(string SKU);
    }
}
