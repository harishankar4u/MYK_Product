
using static Microsoft.AspNetCore.Http.StatusCodes;
namespace Productsvc.API.v1
{
    using MYK.Model.Messages;
    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Productsvc.Constants;
    using Productsvc.Models.Commands;
    using System;

    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion(ServiceConstants.APIVersion.v1)]
    [AllowAnonymous]
    public class TestMessageController : Controller
    {
        private readonly ILogger<TestMessageController> _logger;
        private readonly IMediator _productManager;

        public TestMessageController(IMediator omanager, ILogger<TestMessageController> logger)
        {
            _productManager = omanager;
            _logger = logger;
        }
        /// <summary>
        /// Allows you to place an Event message mimicking an payment success request to process an order 
        /// </summary>
        /// <param name="value"></param>
        /// <returns>Status200OK</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Boolean), Status200OK)]
        public IActionResult Post([FromBody] ProductCreatedEvent value)
        {
            if (string.IsNullOrWhiteSpace(value.EventName) || value.EventName.ToLower() == "string")
                value.EventName = "ProductCreatedEvent";
           var a =  _productManager.Send(new TestMessage(value));
            if (a == null)
                //return BadRequest();
                return StatusCode(StatusCodes.Status502BadGateway);
            else
                return StatusCode(StatusCodes.Status200OK);
        }

    }

}
