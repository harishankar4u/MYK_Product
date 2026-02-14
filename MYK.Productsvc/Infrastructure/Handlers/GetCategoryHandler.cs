using MYK.Cqrs;
using MediatR;
using Microsoft.Extensions.Logging;
using Productsvc.Contracts;
using Productsvc.Models.Queries;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    public class GetCategoryHandler : IRequestHandler<GetCategoryBySellerIdQuery, CqrsResponse>
    {
        private readonly ILogger<GetCategoryHandler> _logger;
        private readonly IProductManager _dataManager;
        public GetCategoryHandler(IProductManager dataManager, ILogger<GetCategoryHandler> logger)
        {
            _logger = logger;
            _dataManager = dataManager;
        }
        public async Task<CqrsResponse> Handle(GetCategoryBySellerIdQuery request, CancellationToken cancellationToken)
        {
            var resp = await _dataManager.GetCategoryAsync(request.sellerId);
            return new CqrsResponse
            {
                Success = true,
                Result = resp,
                StatusCode = (resp is not null) ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotAcceptable,
            };
        }
    }
}
