using Productsvc.Contracts;
using Productsvc.Models.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using MYK.Cqrs;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    /// <summary>
    /// 
    /// </summary>
    public class UploadBlobHandler : IRequestHandler<UploadCommand, CqrsResponse>
    {
        private readonly ILogger<UploadBlobHandler> _logger;
        private readonly IBlobManager _blobManager;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="blobManager"></param>
        /// <param name="logger"></param>
        public UploadBlobHandler(IBlobManager blobManager, ILogger<UploadBlobHandler> logger)
        {
            _logger = logger;
            _blobManager = blobManager;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<CqrsResponse>Handle(UploadCommand command, CancellationToken cancellationToken)
        {
            var binfo = await _blobManager.UploadAsync(command.Request);
            return new CqrsResponse
            {
                Message = binfo.VersionId,
                Success = true,
                StatusCode = System.Net.HttpStatusCode.OK
            };
        }
    }
}
