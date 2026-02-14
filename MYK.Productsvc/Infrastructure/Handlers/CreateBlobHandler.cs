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
    /// CreateBlobHandler
    /// </summary>
    public class CreateBlobHandler : IRequestHandler<CreateBlobCommand, CqrsResponse>
    {
        private readonly ILogger<CreateBlobHandler> _logger;
        private readonly IBlobManager _blobManager;
        /// <summary>
        /// CreateBlobHandler
        /// </summary>
        /// <param name="blobManager"></param>
        /// <param name="logger"></param>
        public CreateBlobHandler(IBlobManager blobManager, ILogger<CreateBlobHandler> logger)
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
        public async Task<CqrsResponse> Handle(CreateBlobCommand request, CancellationToken cancellationToken)
        {
            var binfo = await _blobManager.CreateAsync(request.Request);
            return new CqrsResponse
            {
                Message = binfo.VersionId,
                Success = true,
                StatusCode = System.Net.HttpStatusCode.OK
            };
            /*return new CqrsResponse
            {
                Message = (binfo is true) ? "success":"faild",
                Success = binfo,
                StatusCode = (binfo is true) ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotFound,
            };*/
        }
    }
}
