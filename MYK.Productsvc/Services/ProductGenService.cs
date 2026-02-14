using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MYK.Core;
using Productsvc.Contracts;
using Productsvc.Models.Response;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Productsvc.Services
{
    public class ProductGenService : IProductGenService
    {
        private readonly ILogger<ProductGenService> _logger;
        private readonly string blonMappingEndPoint;
        private readonly string blonMappingBaseURL;
        private readonly IHttpWrapper _httpWrapper;
        private readonly IMapper _mapper;
        public ProductGenService(ILogger<ProductGenService> logger,
            IHttpWrapper httpWrapper,
            IConfiguration config
            )
        {
            _logger = logger;
            _httpWrapper = httpWrapper;
            blonMappingEndPoint = config["APIEndPoints:BlobMapping"];
            blonMappingBaseURL = Environment.GetEnvironmentVariable("ProductGenBaseUrl");
        }
        public async Task<string> GetProductImages(string SKU)
        {
            string url = $"{blonMappingBaseURL}{blonMappingEndPoint}".Replace("$SKU$", SKU);
            try
            {
                var resp = await _httpWrapper.GetAsync<BlobMappingResponse>(url);
                return resp.result.ElementAt(0).m_BlobStorageId+".webp";
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"fetching data from {url} error: {ex}");
                return string.Empty;
            }
        }
    }
}
