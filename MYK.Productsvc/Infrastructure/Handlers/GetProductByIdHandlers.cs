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
    using System;

    public class GetProductByIdHandlers : IRequestHandler<GetProductDetailsByIdQuery, CqrsResponse>
    {
        private readonly ILogger<GetProductByIdHandlers> _logger;
        private readonly IProductManager _dataManager;

        public GetProductByIdHandlers(IProductManager dataManager, 
            ILogger<GetProductByIdHandlers> logger)
        {
            _logger = logger;
            _dataManager = dataManager;
        }

        public async Task<CqrsResponse> Handle(GetProductDetailsByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var resp = await _dataManager.GetByIds(request.req).ConfigureAwait(false);

                return new CqrsResponse()
                {
                    Result = resp,
                    Success = resp.Any(),
                    StatusCode = (resp.Any()) ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotFound
                };
            }
            catch(Exception e)
            {
                return new CqrsResponse()
                {
                    Result = null,
                    Success = false,
                    StatusCode = System.Net.HttpStatusCode.InternalServerError
                };
            }
        }
    }
}
