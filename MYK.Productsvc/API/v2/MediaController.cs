using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MYK.Auth;
using MYK.Auth.Configs;
using MYK.Cqrs;
using Productsvc.Constants;
using Productsvc.Models.Commands;
using Productsvc.Models.Queries;
using Productsvc.Models.Request;
using Productsvc.Models.Response;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace Productsvc.API.v2
{
    [Route("api/v{version:apiVersion}")]
    [ApiController]
    [ApiVersion(ServiceConstants.APIVersion.v2)]
    public class MediaController : Controller
    {
        private readonly ILogger<MediaController> _logger;
        private readonly IMediator _mediator;

        public MediaController(IMediator mediator, ILogger<MediaController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        [Route("file")]
        [AllowAnonymous]
        [HttpPost]
        [ProducesResponseType(typeof(IEnumerable<BlobQueryResponse>), Status200OK)]
        [ProducesResponseType(typeof(CqrsResponse), Status404NotFound)]
        [ProducesResponseType(typeof(CqrsResponse), Status406NotAcceptable)]
        public async Task<CqrsResponse> Get(GetBlobRequest request)
        {

            return await _mediator.Send(new GetBlobQuery(request));
        }

        /// <summary>
        /// Add new stream data
        /// </summary>
        /// <param name="createRequest"></param>
        /// <returns></returns>
        [Authorize(Role.SUADM, Role.SLADM, Role.LADM, Role.BYR, Role.LUSR, Role.SLUSR)]
        [Route("upload")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        [ProducesResponseType(typeof(CqrsResponse), Status201Created)]
        [ProducesResponseType(typeof(CqrsResponse), Status204NoContent)]
        [ProducesResponseType(typeof(CqrsResponse), Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(CqrsResponse), Status406NotAcceptable)]
        public async Task<CqrsResponse> Post([FromForm] CreateBlobRequest createRequest)
        {
            return await _mediator.Send(new CreateBlobCommand(createRequest));

        }

        [Authorize(Role.SUADM, Role.SLADM, Role.LADM, Role.BYR, Role.LUSR, Role.SLUSR)]
        [Route("uploadcms")]
        [HttpPost]
        [ProducesResponseType(typeof(CqrsResponse), Status201Created)]
        [ProducesResponseType(typeof(CqrsResponse), Status204NoContent)]
        [ProducesResponseType(typeof(CqrsResponse), Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(CqrsResponse), Status406NotAcceptable)]
        public async Task<CqrsResponse> Post(CreateContentRequest createRequest)
        {
            return await _mediator.Send(new CreateContentCommand(createRequest));

        }

        [Authorize(Role.SUADM, Role.SLADM, Role.LADM, Role.BYR, Role.LUSR, Role.SLUSR)]
        [HttpDelete("remove")]
        [ProducesResponseType(typeof(CqrsResponse), Status200OK)]
        [ProducesResponseType(typeof(CqrsResponse), Status404NotFound)]
        [ProducesResponseType(typeof(CqrsResponse), Status500InternalServerError)]
        [ProducesResponseType(typeof(CqrsResponse), Status406NotAcceptable)]
        public async Task<CqrsResponse> Delete(DeleteBlobRequest deleteBlobRequest)
        {
            return await _mediator.Send(new DeleteBlobCommand(deleteBlobRequest));
        }
    }
}
