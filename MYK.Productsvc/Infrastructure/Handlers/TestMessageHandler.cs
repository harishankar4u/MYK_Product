namespace Productsvc.Infrastructure.Handlers
{
    using MYK.Cqrs;
    using MYK.Infrastructure.Events.Interfaces;
    using MediatR;
    using Microsoft.Extensions.Logging;
    using Productsvc.Models.Commands;
    using System.Threading;
    using System.Threading.Tasks;

    public class TestMessageHandler : IRequestHandler<TestMessage, CqrsResponse>
    {
        private readonly ILogger<TestMessageHandler> _logger;
        private readonly IEventbus _eventBusService;
        public TestMessageHandler(IEventbus eventBusService, ILogger<TestMessageHandler> logger)
        {
            _logger = logger;
            _eventBusService = eventBusService;
        }
        public async Task<CqrsResponse> Handle(TestMessage request, CancellationToken cancellationToken)
        {
            await _eventBusService.Publish(request.ProductCreatedEvent).ConfigureAwait(false);
            return new CqrsResponse { Success = true };
        }
    }

}
