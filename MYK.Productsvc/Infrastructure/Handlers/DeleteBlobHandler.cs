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
    /// DeleteBlobHandler
    /// </summary>
    public class DeleteBlobHandler : IRequestHandler<DeleteBlobCommand, CqrsResponse>
    {
        private readonly ILogger<DeleteBlobHandler> _logger;
        private readonly IBlobManager _blobManager;
        /// <summary>
        /// DeleteBlobHandler
        /// </summary>
        /// <param name="blobManager"></param>
        /// <param name="logger"></param>
        public DeleteBlobHandler(IBlobManager blobManager, ILogger<DeleteBlobHandler> logger)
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
        public async Task<CqrsResponse> Handle(DeleteBlobCommand request, CancellationToken cancellationToken)
        {
            var res = await _blobManager.DeleteAsync(request.Request);
            return new CqrsResponse {
                Success = res,
                Message = res ? "File has been deleted" : "Unable to delete the file",
                StatusCode = (res)?System.Net.HttpStatusCode.OK: System.Net.HttpStatusCode.NotFound
            };
        }
    }
}
