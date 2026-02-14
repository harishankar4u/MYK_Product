using MYK.Cqrs;
using MediatR;
using Productsvc.Models.Request;
namespace Productsvc.Models.Commands
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ProductRequest"></param>
    public record CreateProductCommand(CreateProductRequest ProductRequest) : IRequest<CqrsResponse>;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ProductRequest"></param>
    public record UpdateProductCommand(UpdateProductRequest ProductRequest) : IRequest<CqrsResponse>;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="skuId"></param>
    public record DeleteProductCommand(string skuId) : IRequest<CqrsResponse>;

}
