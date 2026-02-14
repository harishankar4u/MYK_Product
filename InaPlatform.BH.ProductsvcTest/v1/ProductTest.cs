using FluentAssertions;
using InaPlatform.BH.Data;
using Microsoft.Extensions.Logging;
using Moq;
using Productsvc.Contracts;
using Productsvc.Data.Entity;
using Productsvc.Infrastructure.Handlers;
using Productsvc.Models;
using Productsvc.Models.Commands;
using Productsvc.Models.Queries;
using Productsvc.Models.Response;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace InaPlatform.BH.ProductsvcTest.v1
{
    public class ProductTest
    {
        private readonly Mock<IProductManager> _mockDataManager;
        public ProductTest()
        {
            _mockDataManager = MockProductRepository.GetMockCategoryRepository();
        }
        [Fact]
        public async Task GET_ALL_PRODUCT()
        {
            //Arrange
            var logger = Mock.Of<ILogger<GetProductHandlers>>();
            UrlQueryParameters urlQueryParameters = new()
            {
                PageNumber = 1,
                PageSize = 1,
                IncludeCount = true,
            };
            GetProductDetailsQuery query = new(urlQueryParameters);
            GetProductHandlers handlers = new(_mockDataManager.Object, logger);
            //Act
            var resp = await handlers.Handle(query, CancellationToken.None).ConfigureAwait(false);
            //Assert
            resp.Should().NotBeNull();
            resp.Should().BeAssignableTo<List<ProductQueryResponse>>();
        }
        [Theory]
        [InlineData("SKu-i8yw-87s7e","sellerId-902292")]
        public async Task GET_PRODUCT_BY_SKY_ID(string SKU, string sellerId)
        {
            //Arrange
            var logger =  Mock.Of<ILogger<GetProductByIdHandlers>>();
            string product = "pro7-tgd7-8iu";
            GetProductDetailsByIdQuery query = new(product, SKU, sellerId);
            GetProductByIdHandlers handlers = new(_mockDataManager.Object, logger);
            //Act
            var resp = await handlers.Handle(query, CancellationToken.None).ConfigureAwait(false);
            //Assert
            resp.Success.Should().BeTrue();
            resp.Result.Should().BeAssignableTo<List<ProductQueryResponse>>();
        }
        [Theory]
        [InlineData("asc-1hu89-u34csc")]
        public async Task GET_PRODUCT_BY_PRODUCT_ID(string productID)
        {
            //Arrange
            var logger =  Mock.Of<ILogger<GetProductByIdHandlers>>();
            string Sku = null;
            string sellerId = null;
            GetProductDetailsByIdQuery query = new(productID, Sku, sellerId);
            GetProductByIdHandlers handler = new(_mockDataManager.Object, logger);
            //Act
            var resp = await handler.Handle(query, CancellationToken.None).ConfigureAwait(false);
            //Assert
            resp.Success.Should().BeTrue();
            resp.Result.Should().BeAssignableTo<List<ProductQueryResponse>>();
        }
        [Fact]
        public async Task POST_CREATE_PRODUTDETAILS()
        {
            //Arrange
            var logger =  Mock.Of<ILogger<CreateProductHandler>>();
            var productDeatils = new CreateProductRequest
            {
                Price = 1500,
                ProductAttributes = new List<ProductAttribute>() 
                {
                    new ProductAttribute
                    {
                        A_Key = "Color",
                        A_Value = "Green"
                    },
                    new ProductAttribute
                    {
                        A_Key = "Size",
                        A_Value = "S"
                    }
                },
                Category = "Textile",
                Delivery =new ProductDeliveryDetail
                {
                    cashOnDelivery = "NO",
                    refundable = "No",
                    returnable = "No"
                },
                Description = "you Can use Also use Summer " +
                "winter and its also primium so don't worry " +
                "you can do machine wash",
                Gender = "Shirt",
                Address ="KA",
                ProductId = "pro2-009-72727-uys6",
                Fact = "Cloth",
                SKU = "sku-u8y6-isusu6",
                Title = "Men green shirt use for all session"
            };

            CreateProductHandler handler = new(_mockDataManager.Object, logger);
            CreateProductCommand command = new(productDeatils);
            //Act
            var resp = await handler.Handle(command, CancellationToken.None).ConfigureAwait(false);
            //Assert
            resp.Success.Should().BeTrue();
        }
        [Fact]
        public async Task PUT_UPDATE_PRODUCT_DETAILS()
        {
            //Arrange
            var logger = Mock.Of<ILogger<UpdateProductHandler>>();
            UpdateProductRequest updateProduct = new() 
            {
                Price = 1500,
                ProductAttributes = new List<ProductAttribute>() 
                {
                    new ProductAttribute
                    {
                        A_Key = "Color",
                        A_Value = "Green"
                    },
                    new ProductAttribute
                    {
                        A_Key = "Size",
                        A_Value = "S"
                    }
                },
                Category = "Textile",
                Delivery =new ProductDeliveryDetail
                {
                    cashOnDelivery = "NO",
                    refundable = "No",
                    returnable = "No"
                },
                Description = "you Can use Also use Summer " +
                "winter and its also primium so don't worry " +
                "you can do machine wash",
                Gender = "Shirt",
                Address ="KA",
                ProductId = "pro2-009-72727-uys6",
                Fact = "Cloth",
                SKU = "SKu-i8yw-87s7e",
                Title = "Men green shirt use for all season"
            };
            UpdateProductCommand command = new(updateProduct);
            UpdateProductHandler handler = new(_mockDataManager.Object, logger);
            //Act
            var resp = await handler.Handle(command,CancellationToken.None);
            //Assert
            resp.Success.Should().BeTrue();
        }
        [Theory]
        [InlineData("SKu-i8yw-87s7e")]
        public async Task DELETE_PRODUCT_BY_SKUID(string sku)
        {
            //Arrange
            var logger = Mock.Of<ILogger<DeleteProductHandler>>();
            DeleteProductCommand command = new(sku);
            DeleteProductHandler handler = new(_mockDataManager.Object, logger);
            //Act
            var resp = await handler.Handle(command,CancellationToken.None);
            //Assert
            resp.Success.Should().BeTrue();

        }

    }
}
