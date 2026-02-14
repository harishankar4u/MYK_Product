using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace Productsvc.API.v2
{
    using Constants;
    using MYK.Auth;
    using MYK.Auth.Configs;
    using MYK.Cqrs;
    using MYK.Data;
    using MediatR;
    using Models.Commands;
    using Models.Queries;
    using Models.Response;
    using Productsvc.Models;
    using Productsvc.Models.Request;
    using FluentValidation;
    using System.Diagnostics;
    using System;

    /// <summary>
    /// ProductsController
    /// </summary>
    [Route("api/v{version:apiVersion}")]
    [ApiController]
    [ApiVersion(ServiceConstants.APIVersion.v2)]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;
        private readonly IMediator _productManager;
        /// <summary>
        /// FavoritesController
        /// </summary>
        /// <param name="ProManager"></param>
        /// <param name="logger"></param>
        public ProductsController(IMediator ProManager, ILogger<ProductsController> logger)
        {
            _productManager = ProManager;
            _logger = logger;
        }
        [AllowAnonymous]
        [HttpGet("info")]
        [ProducesResponseType(typeof(IEnumerable<ProductDetailsResponse>), Status200OK)]
        [ProducesResponseType(typeof(CqrsResponse), Status404NotFound)]
        public async Task<CqrsResponse> GetProduct([FromQuery] ProductsRequest value)
        {
            CqrsResponse resp = new CqrsResponse();
#if DEBUG
            var stopwatch = Stopwatch.StartNew();
            resp = await _productManager.Send(new GetProductDetailsByIdQuery(value));
            stopwatch.Stop();
            Console.WriteLine($"Total elapsed time: {stopwatch.ElapsedMilliseconds} ms");
#else
            resp = await _productManager.Send(new GetProductDetailsByIdQuery(value));

#endif
            return resp;
        }

        /// <summary>
        /// GetAll by Filer
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("qry")]
        [ProducesResponseType(typeof(IEnumerable<ProductSearchQueryResponse>), Status200OK)]
        [ProducesResponseType(typeof(CqrsResponse), Status404NotFound)]
        public async Task<CqrsResponse> GetByText([FromQuery] ProductSearchRequest request, [FromQuery] UrlQueryParameters urlQueryParameters)
        {
            var resp = new CqrsResponse();
#if DEBUG
            var stopwatch = Stopwatch.StartNew();
            resp = await _productManager.Send(new GetProductDetailsByTextQuery(request, urlQueryParameters));
            stopwatch.Stop();
            Console.WriteLine($"Total elapsed time: {stopwatch.ElapsedMilliseconds} ms");
#else
            resp = await _productManager.Send(new GetProductDetailsByTextQuery(request, urlQueryParameters));

#endif
            return resp;
        }

        /// <summary>
        /// Add
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
       //[Authorize(Role.SUADM, Role.SLADM, Role.SLUSR)]
        [Route("add")]
        [HttpPost]
        [ProducesResponseType(typeof(CqrsResponse), Status201Created)]
        [ProducesResponseType(typeof(CqrsResponse), Status204NoContent)]
        [ProducesResponseType(typeof(CqrsResponse), Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(CqrsResponse), Status406NotAcceptable)]
        public async Task<CqrsResponse> Add([FromBody] CreateProductRequest value)
        {
            return await _productManager.Send(new CreateProductCommand(value));
        }
        /// <summary>
        /// Update
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [Authorize(Role.SUADM, Role.SLADM, Role.SLUSR)]
        [HttpPut("edit")]
        [ProducesResponseType(typeof(CqrsResponse), Status200OK)]
        [ProducesResponseType(typeof(CqrsResponse), Status204NoContent)]
        public async Task<CqrsResponse> Update([FromBody] UpdateProductRequest value)
        {
            var validationResult = new UpdateProductRequestValidator().Validate(value);
            if (!validationResult.IsValid)
                return validationResult.ValidationResponse();
            return await _productManager.Send(new UpdateProductCommand(value));
            //return new ApiResponse(result: resp, statusCode: (int)resp.StatusCode);
        }

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="skuid"></param>
        /// <returns></returns>
        [Authorize(Role.SUADM, Role.SLADM, Role.SLUSR)]
        [HttpDelete("{skuid}")]
        [ProducesResponseType(typeof(CqrsResponse), Status200OK)]
        [ProducesResponseType(typeof(CqrsResponse), Status204NoContent)]
        [ProducesResponseType(typeof(CqrsResponse), Status500InternalServerError)]
        public async Task<CqrsResponse> Delete(string skuid)
        {
            return await _productManager.Send(new DeleteProductCommand(skuid));
        }
        [AllowAnonymous]
        [HttpGet("{sellerId}/category")]
        [ProducesResponseType(typeof(IEnumerable<ProductDetailsResponse>), Status200OK)]
        [ProducesResponseType(typeof(CqrsResponse), Status404NotFound)]
        public async Task<CqrsResponse> GetCategory(string sellerId)
        {
            return await _productManager.Send(new GetCategoryBySellerIdQuery(sellerId));
        }
        [AllowAnonymous]
        [HttpGet("seller/")]
        [ProducesResponseType(typeof(IEnumerable<LiteProductsResponse>), Status200OK)]
        [ProducesResponseType(typeof(CqrsResponse), Status404NotFound)]
        public async Task<CqrsResponse> GetSellerId([FromQuery] SellerIdRequest value)
        {
            return await _productManager.Send(new GetSellerIdQuery(value));
        }
    }
}
