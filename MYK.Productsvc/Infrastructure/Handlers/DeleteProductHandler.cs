using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    using Contracts;
    using MYK.Cqrs;
    using Models.Commands;
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, CqrsResponse>
    {
        private readonly ILogger<DeleteProductHandler> _logger;
        private readonly IProductManager _dataManager;
        public DeleteProductHandler(IProductManager dataManager, ILogger<DeleteProductHandler> logger)
        {
            _logger = logger;
            _dataManager = dataManager;
        }

        public async Task<CqrsResponse> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var resp = await _dataManager.DeleteAsync(request.skuId);
            return new CqrsResponse
            {
                Success = resp,
                Result = resp,
                StatusCode = (resp is true) ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotAcceptable,
            };
        }
    }
}
