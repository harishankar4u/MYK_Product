using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Productsvc.Infrastructure.Handlers
{
    using Productsvc.Contracts;
    using Productsvc.Models.Queries;
    using MYK.Cqrs;

    public class GetBlobURLHandler : IRequestHandler<GetUrlQuery, CqrsResponse>
    {
        private readonly ILogger<GetBlobURLHandler> _logger;
        private readonly IBlobManager _blobManager;
        /// <summary>
        /// GetBlobHandler
        /// </summary>
        /// <param name="blobManager"></param>
        /// <param name="logger"></param>
        public GetBlobURLHandler(IBlobManager blobManager, ILogger<GetBlobURLHandler> logger)
        {
            _logger = logger;
            _blobManager = blobManager;
        }
        public async Task<CqrsResponse> Handle(GetUrlQuery request, CancellationToken cancellationToken)
        {
            var resp = await _blobManager.GetAsync(request.directory, request.fileNameWithextension, request.minutes);
            return new CqrsResponse
            {
                Result = resp,
                Success = (resp is not null) ? true : false,
                StatusCode = (resp is not null) ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.NotFound,
            };
        }
    }
}
