using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    using Contracts;
    using MYK.Cqrs;
    using Models.Commands;

    public class CreateProductHandler : IRequestHandler<CreateProductCommand, CqrsResponse>
    {
        private readonly ILogger<CreateProductHandler> _logger;
        private readonly IProductManager _dataManager;
        public CreateProductHandler(IProductManager dataManager, ILogger<CreateProductHandler> logger)
        {
            _logger = logger;
            _dataManager = dataManager;
        }

        public async Task<CqrsResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var resp = await _dataManager.CreateAsync(request.ProductRequest);
            return new CqrsResponse
            {
                Success = resp,
                Result = resp,
                StatusCode = (resp is true) ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotAcceptable,
            };
        }
    }
}
