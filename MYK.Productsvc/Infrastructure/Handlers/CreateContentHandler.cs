using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    using Productsvc.Contracts;
    using Models.Commands;
    using MYK.Cqrs;

    /// <summary>
    /// CreateContentHandler
    /// </summary>
    public class CreateContentHandler : IRequestHandler<CreateContentCommand, CqrsResponse>
    {
        private readonly ILogger<CreateContentHandler> _logger;
        private readonly IBlobManager _blobManager;
        /// <summary>
        /// CreateContentHandler
        /// </summary>
        /// <param name="blobManager"></param>
        /// <param name="logger"></param>
        public CreateContentHandler(IBlobManager blobManager, ILogger<CreateContentHandler> logger)
        {
            _logger = logger;
            _blobManager = blobManager;
        }
        /// <summary>
        /// Handle the create request
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<CqrsResponse> Handle(CreateContentCommand request, CancellationToken cancellationToken)
        {
            var binfo = await _blobManager.CreateContentsAsync(request.Request);
            return new CqrsResponse
            {
                Message = binfo.VersionId,
                Success = true,
                StatusCode = System.Net.HttpStatusCode.OK
            };
        }
    }
}
