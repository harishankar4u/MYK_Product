using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    using Productsvc.Contracts;
    using Productsvc.Models.Queries;
    using MYK.Cqrs;
    using System.Linq;

    /// <summary>
    /// GetBlobHandler
    /// </summary>
    public class GetBlobHandler:IRequestHandler<GetBlobQuery, CqrsResponse>
    {
        private readonly ILogger<GetBlobHandler> _logger;
        private readonly IBlobManager _blobManager;
        /// <summary>
        /// GetBlobHandler
        /// </summary>
        /// <param name="blobManager"></param>
        /// <param name="logger"></param>
        public GetBlobHandler(IBlobManager blobManager, ILogger<GetBlobHandler> logger)
        {
            _logger = logger;
            _blobManager = blobManager;
        }
        public async Task<CqrsResponse> Handle(GetBlobQuery request, CancellationToken cancellationToken)
        {
            var resp =  await _blobManager.GetByIdAsync(request.Request);
            return new CqrsResponse
            {
                Result = resp,
                Success = (resp.Count() != 0) ? true : false,
                StatusCode = (resp.Count() != 0) ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotFound,
            };
        }
    }
}
