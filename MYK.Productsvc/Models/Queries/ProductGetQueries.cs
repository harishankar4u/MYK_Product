using MediatR;

namespace Productsvc.Models.Queries
{
    using MYK.Cqrs;
    using MYK.Data;
    using Productsvc.Models.Request;

    public record GetCategoryBySellerIdQuery(string sellerId) : IRequest<CqrsResponse>;
    public record GetProductDetailsByIdQuery(ProductsRequest req) : IRequest<CqrsResponse>;/*, ICacheable
    {
        public string CacheKey => $"_subscriptionsvc.GetALlSubscriptionByIdQuery{productId}+{sku}+{sellerId}";
    }*/
    public record GetProductDetailsByTextQuery(ProductSearchRequest productSearchRequest, UrlQueryParameters urlQueryParameters) : IRequest<CqrsResponse>;
    public record GetSellerIdQuery(SellerIdRequest SellerIdRequest):IRequest<CqrsResponse>;
}
