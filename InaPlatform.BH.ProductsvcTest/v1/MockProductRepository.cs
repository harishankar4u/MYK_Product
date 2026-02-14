using AutoMapper;
using AutoWrapper;
using InaPlatform.BH.Data;
using Moq;
using Productsvc.Contracts;
using Productsvc.Data.Entity;
using Productsvc.Models;
using Productsvc.Models.Response;
using System.Collections.Generic;
using System.Linq;

namespace InaPlatform.BH.ProductsvcTest.v1
{
    public static class MockProductRepository
    {
        
        public static Mock<IProductManager> GetMockCategoryRepository() 
        {
            List<ProductAttribute> productAttribute = new() { 
                new ProductAttribute {
                A_Key = "Colour",
                A_Value = "Green"
                },
                new ProductAttribute
                {
                    A_Value = "M",
                    A_Key = "Size"
                }
            };
            ProductDeliveryDetail delivery = new() 
            { 
                refundable = "NO",
                returnable  = "Yes",
                cashOnDelivery = "No"
            }; 
            var productDetails = new List<ProductQueryResponse>
            {
                new ProductQueryResponse
                {
                    ProductId = "asc-1hu89-u34csc",
                    Price = "1500",
                    ProductAttributes = productAttribute,
                    fact ="jeans",
                    Category = "Cloth",
                    SKU = "SKu-i8yw-87s7e",
                    gender = "M",
                    Description = "This is Product For Testing",
                    address = "KA",
                    Title = "UCB Green Jeans",
                    Delivery = delivery
                },
            };
            var mockrepo = new Mock<IProductManager>();
            mockrepo.Setup(m => m.GetAllAsync(It.IsAny<UrlQueryParameters>())).ReturnsAsync((UrlQueryParameters urlQueryParameters) =>
            {
                List<ProductQueryResponse> productDetail = new();
                productDetail = productDetails;
                return productDetail;
            });
            mockrepo.Setup(m => m.GetBySku(It.IsAny<string>())).ReturnsAsync((string sku)=>
            {
                var searchProduct = productDetails.FindAll(sp => sp.SKU == sku);
                return searchProduct;
            });
            mockrepo.Setup(m => m.GetByProductId(It.IsAny<string>())).ReturnsAsync((string productId) => 
            {
                var searchProduct = productDetails.FindAll(sp => sp.ProductId == productId);
                return searchProduct;
            });
            mockrepo.Setup(m => m.CreateAsync(It.IsAny<CreateProductRequest>())).ReturnsAsync((CreateProductRequest request) => { 
                if(request is  null)
                {
                    return false;
                }
                else
                {
                    productDetails.Add(new ProductQueryResponse { 
                    Price = request.Price.ToString(),
                    ProductAttributes = request.ProductAttributes,
                    ProductId = request.ProductId,
                    fact = request.Fact,
                    Description = request.Description,
                    gender = request.Gender,
                    SKU = request.SKU,
                    Category = request.Category,
                    Delivery = request.Delivery,
                    Title = request.Title
                    });
                    return true;
                }
            });
            mockrepo.Setup(m => m.UpdateAsync(It.IsAny<UpdateProductRequest>())).ReturnsAsync((UpdateProductRequest request) => {
                if (string.IsNullOrEmpty(request.SKU))
                    return false;
                else
                {
                    List<ProductAttribute> productAttribute = new();
                    var searchProduct = productDetails.FirstOrDefault(sp => sp.SKU == request.SKU);
                    foreach(var item in request.ProductAttributes)
                    {
                        productAttribute.Add(new ProductAttribute
                        {
                            A_Key = item.A_Key,
                            A_Value = item.A_Value,
                        });
                    }
                    searchProduct.ProductAttributes= productAttribute;
                    searchProduct.Category = request.Category;
                    searchProduct.Delivery = request.Delivery;
                    searchProduct.Title = request.Title;
                    searchProduct.Price = request.Price.ToString();
                    return true;
                }
            });
            mockrepo.Setup(m => m.DeleteAsync(It.IsAny<string>())).ReturnsAsync((string sku) =>
            {
                var searchProduct = productDetails.FirstOrDefault(sp => sp.SKU == sku);
                return searchProduct is not null;
            });
            return mockrepo;
        
        }
    }
}
