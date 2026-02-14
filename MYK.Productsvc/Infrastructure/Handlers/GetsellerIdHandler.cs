using MYK.Cqrs;
using MediatR;
using Microsoft.Extensions.Logging;
using Productsvc.Contracts;
using Productsvc.Models.Queries;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    public class GetsellerIdHandler : IRequestHandler<GetSellerIdQuery, CqrsResponse>
    {
        private readonly ILogger<GetsellerIdHandler> _logger;
        private readonly IProductManager _productManager;
        public GetsellerIdHandler(ILogger<GetsellerIdHandler> logger,
            IProductManager productManager)
        {
            _logger = logger;
            _productManager = productManager;
        }
        public async Task<CqrsResponse> Handle(GetSellerIdQuery getSellerIdQuery, CancellationToken cancellationToken)
        {
            var resp = await _productManager.GetSellerId(getSellerIdQuery.SellerIdRequest).ConfigureAwait(false);

            return new CqrsResponse
            {
                Result = resp,
            };
        }
    }
}
