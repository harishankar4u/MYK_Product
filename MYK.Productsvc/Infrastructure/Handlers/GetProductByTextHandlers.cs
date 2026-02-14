using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    using Contracts;
    using MYK.Cqrs;
    using Models.Queries;
    using System.Linq;

    public class GetProductByTextHandlers : IRequestHandler<GetProductDetailsByTextQuery, CqrsResponse>
    {
        private readonly ILogger<GetProductByTextHandlers> _logger;
        private readonly IProductManager _dataManager;
        public GetProductByTextHandlers(IProductManager dataManager, ILogger<GetProductByTextHandlers> logger)
        {
            _logger = logger;
            _dataManager = dataManager;
        }

        public async Task<CqrsResponse> Handle(GetProductDetailsByTextQuery request, CancellationToken cancellationToken)
        {
            var resp =  await _dataManager.GetByText(request.productSearchRequest, request.urlQueryParameters);
            if(resp.Count() > 0)
            {
                return new CqrsResponse()
                {
                    Result = resp,
                    Success = true,
                    StatusCode = System.Net.HttpStatusCode.OK,
                };
            }
            return new CqrsResponse()
            {
                Result = resp,
                Success = false,
                StatusCode = System.Net.HttpStatusCode.OK,
                Message = "Product not found"
            };

        }
    }
}
