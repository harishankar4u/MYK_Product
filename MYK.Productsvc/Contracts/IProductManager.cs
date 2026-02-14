using MYK.Data;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Productsvc.Contracts
{
    using Productsvc.Models;
    using Productsvc.Models.Request;
    using Productsvc.Models.Response;

    public interface IProductManager
    {
       // Task<IEnumerable<ProductQueryResponse>> GetBAllseller();// have to reomve this will not work
        Task<IEnumerable<ProductDetailsResponse>> GetBySku(string sku);
        Task<IEnumerable<ProductSearchQueryResponse>> GetByText(ProductSearchRequest request, UrlQueryParameters urlQueryParameters);
        Task<IEnumerable<ProductDetailsResponse>> GetByIds(ProductsRequest req);
        Task<bool> CreateAsync(CreateProductRequest productRequest);
        Task<bool> UpdateAsync(UpdateProductRequest productRequest);
        Task<bool> DeleteAsync(string skuId);
        Task<IEnumerable<CategoryResponse>> GetCategoryAsync(string sellerId);
        Task<LiteProductsResponse> GetSellerId(SellerIdRequest sellerIdRequest);
    }
}
