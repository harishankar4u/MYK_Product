using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    using Contracts;
    using MYK.Cqrs;
    using MYK.Infrastructure.Events.Interfaces;
    using MYK.Model.Messages;
    using Models.Commands;

    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, CqrsResponse>
    {
        private readonly ILogger<UpdateProductHandler> _logger;
        private readonly IProductManager _dataManager;
        private readonly IProductGenService _productGenService;
        private readonly IEventbus _eventbus;
        public UpdateProductHandler(IProductManager dataManager,
            ILogger<UpdateProductHandler> logger,
            IEventbus eventbus,
            IProductGenService productGenService
            )
        {
            _logger = logger;
            _dataManager = dataManager;
            _eventbus = eventbus;
            _productGenService = productGenService;
        }

        public async Task<CqrsResponse> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            bool resp = await _dataManager.UpdateAsync(request.ProductRequest);
            string imageResp = await _productGenService.GetProductImages(request.ProductRequest.SKU);
            ProductUpdatedEvent productUpdatedEvent = new()
            {
                Description = request.ProductRequest.Description,
                SKU = request.ProductRequest.SKU,
                Title = request.ProductRequest.Title,
               // UnitCost = request.ProductRequest.SellingPrice+100, //anand told me to add 100
                UnitCost = request.ProductRequest.SellingPrice, //anand told me to remove 100
                ImageName = imageResp,
                GST= request.ProductRequest.ProductGST
            };
            await _eventbus.Publish(productUpdatedEvent);
            return new CqrsResponse
            {
                Success = resp,
                Result = resp,
                StatusCode = (resp is true) ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotAcceptable,
            };
        }
    }
}
