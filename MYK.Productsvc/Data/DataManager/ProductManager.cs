using Mapster;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MYK.Core.Extensions;
using MYK.Data;
using Productsvc.Constants;
using Productsvc.Contracts;
using Productsvc.Data.Entity;
using Productsvc.Models;
using Productsvc.Models.Request;
using Productsvc.Models.Response;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Productsvc.Data.DataManager
{
    /// <summary>
    /// 
    /// </summary>
    public class ProductManager : IProductManager, IDisposable
    {
        private readonly ILogger<ProductManager> _logger;
        private readonly MongoClient _client;
        private readonly IMongoCollection<ProductDetails> _CreateCollection;
        private readonly IMongoCollection<BsonDocument> _GetCotegCollection;
        private readonly IBlobManager _blobManager;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cosmosDbFactory"></param>
        /// <param name="mapper"></param>
        /// <param name="logger"></param>
        /// <param name="elasticClient"></param>
        public ProductManager(ILogger<ProductManager> logger, IBlobManager blobManager)
        {
            _logger = logger;
            _blobManager = blobManager;
            _client = new MongoClient(Environment.GetEnvironmentVariable(ServiceConstants.DatabaseConnectionString).DecodingFromBase64());
            var data = _client.GetDatabase(Environment.GetEnvironmentVariable("DatabaseName"));
            _CreateCollection = data.GetCollection<ProductDetails>(Environment.GetEnvironmentVariable("CollectionName"));
            _GetCotegCollection = data.GetCollection<BsonDocument>(Environment.GetEnvironmentVariable("CollectionName"));
        }
        /// <summary>
        /// this function use for remove multipleSpace from string
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public string ReplaceMultipleSpaces(string text)
        {
            string pattern = @"\s+";
            string replacement = " ";
            Regex regex = new Regex(pattern);
            string result = regex.Replace(text, replacement);
            return result;
        }
        /// <summary>
        /// this end point will help to create product.
        /// </summary>
        /// <param name="productRequest"></param>
        /// <returns></returns>
        public async Task<bool> CreateAsync(CreateProductRequest productRequest)
        {
            ProductDetails product = new()
            {
                //id = productRequest.SKU,
                productId = productRequest.ProductId,
                title = productRequest.Title,
                fabric = productRequest.Fabric,
                color = productRequest.Color,
                size = productRequest.Size,
                description = productRequest.Description,
                category = productRequest.Category,
                fact = productRequest.Fact,
                gender = productRequest.Gender,
                address = productRequest.Address,
                country = productRequest.Country,
                sellerId = productRequest.SellerId,
                SKU = productRequest.SKU,
                price = productRequest.Price,
                sellingPrice = productRequest.SellingPrice,
                delivery = productRequest.Delivery,
                productAttributes = productRequest.ProductAttributes,
                bannderId = productRequest.BannderId,
                bannderDiscription = productRequest.BannderDiscription,
                makeInIndia = productRequest.MakeInIndia,
                vegan = productRequest.Vegan,
                handmade = productRequest.Handmade,
                productGST = productRequest.ProductGST,
                date = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"), // Get the current date and time and convert it to a string,
                active = true
            };
            var attVal = string.Join(' ', product.productAttributes).Replace("ProductAttribute", string.Empty);
            product.search = ($"{product.title} {product.description} {product.price} {product.category} {product.address} {product.gender} {product.country} {product.color} {attVal} {product.fabric} {product.fact} {product.price} {product.sellingPrice}")
                .Replace("{", string.Empty).Replace(",", string.Empty).Replace("}", string.Empty)
                .Replace("A_Key = ", string.Empty).Replace("A_Value = ", string.Empty).ToLower();
            // clean the search variable
            product.search = ReplaceMultipleSpaces(product.search);
#if DEBUG
            Console.WriteLine(product);
            Console.WriteLine(product.active);
#endif
            try
            {
                //var prodVal = await _cosmosDbFactory.AddAsync<ProductDetails>(product);
                await _CreateCollection.InsertOneAsync(product);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"product was not created in cosmos db message:{ex.Message}");
                _logger.LogError($"product was not created in cosmos db innerexception:{ex.InnerException}");
                return false;
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="productRequest"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(UpdateProductRequest productRequest)
        {
            try
            {

                var filter = Builders<ProductDetails>.Filter.Eq(p => p.productId, productRequest.SKU);

                var attVal = string.Join(' ', productRequest.ProductAttributes).Replace("ProductAttribute", string.Empty);
                string search = ($"{productRequest.Title} {productRequest.Description} {productRequest.Price} {productRequest.Category} {productRequest.Address} {productRequest.Gender} {productRequest.Country} {productRequest.Color} {attVal} {productRequest.Fabric} {productRequest.Fact} {productRequest.Price} {productRequest.SellingPrice}")
                    .Replace("{", string.Empty).Replace(",", string.Empty).Replace("}", string.Empty)
                    .Replace("A_Key = ", string.Empty).Replace("A_Value = ", string.Empty)
                    .ToLower();

                search = ReplaceMultipleSpaces(search);

                var update = Builders<ProductDetails>.Update
                    //.Set(p => p.id, productRequest.SKU)
                    .Set(p => p.productId, productRequest.ProductId)
                    .Set(p => p.title, productRequest.Title)
                    .Set(p => p.fabric, productRequest.Fabric)
                    .Set(p => p.color, productRequest.Color)
                    .Set(p => p.size, productRequest.Size)
                    .Set(p => p.description, productRequest.Description)
                    .Set(p => p.category, productRequest.Category)
                    .Set(p => p.fact, productRequest.Fact)
                    .Set(p => p.gender, productRequest.Gender)
                    .Set(p => p.address, productRequest.Address)
                    .Set(p => p.country, productRequest.Country)
                    .Set(p => p.SKU, productRequest.SKU)
                    .Set(p => p.sellerId, productRequest.SellerId)
                    .Set(p => p.price, productRequest.Price)
                    .Set(p => p.sellingPrice, productRequest.SellingPrice)
                    .Set(p => p.delivery, productRequest.Delivery)
                    .Set(p => p.productAttributes, productRequest.ProductAttributes)
                    .Set(p => p.bannderId, productRequest.BannderId)
                    .Set(p => p.bannderDiscription, productRequest.BannderDiscription)
                    .Set(p => p.makeInIndia, productRequest.MakeInIndia)
                    .Set(p => p.vegan, productRequest.Vegan)
                    .Set(p => p.handmade, productRequest.Handmade)
                    .Set(p => p.productGST, productRequest.ProductGST)
                    .Set(p => p.date, DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"))
                    .Set(p => p.active, productRequest.Active)
                    .Set(p => p.search, search);
                await _CreateCollection.UpdateOneAsync(filter, update);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Update document unsucceeded from cosmos db.{ex}");
                return false;
            }

        }

        public async Task<bool> DeleteAsync(string skuId)
        {
            try
            {

                ProductsRequest productsRequest = new()
                {
                    productId = null,
                    sellerId = null,
                    sku = skuId
                };
                var resp = await GetByIds(productsRequest).ConfigureAwait(false);
                UpdateProductRequest updateProduct = new();
                foreach (var item in resp)
                {
                    updateProduct.SKU = item.SKU;
                    updateProduct.ProductId = item.ProductId;
                    updateProduct.Title = item.Title;
                    updateProduct.Size = item.Size;
                    updateProduct.Description = item.Description;
                    updateProduct.Fabric = item.Fabric;
                    updateProduct.Color = item.Color;
                    updateProduct.Gender = item.Gender;
                    updateProduct.Category = item.Category;
                    updateProduct.Address = item.Address;
                    updateProduct.Country = item.Country;
                    updateProduct.Fact = item.Fact;
                    updateProduct.SellerId = item.SellerId;
                    updateProduct.Price = item.Price.ToInt32();
                    updateProduct.SellingPrice = item.SellingPrice.ToInt32();
                    updateProduct.Delivery = item.Delivery;
                    updateProduct.ProductAttributes = item.ProductAttributes;
                    updateProduct.Active = false;
                }
                bool respo = await UpdateAsync(updateProduct).ConfigureAwait(false);
                return respo;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Delete document unsucceeded from cosmos db{ex}");
                return false;
            }

        }

        public async Task<IEnumerable<CategoryResponse>> GetCategoryAsync(string sellerId)
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("SellerId", sellerId),
                    Builders<BsonDocument>.Filter.Eq("Active", true)
                );

                var categories = await _GetCotegCollection
                    .Find(filter)
                    .Project<BsonDocument>(Builders<BsonDocument>.Projection.Include("Category"))
                    .ToListAsync();

                // Extract category values and remove duplicates
                var distinctCategories = categories
                    .Select(c => c.GetValue("Category").ToString())
                    .Distinct()
                    .Select(c => new CategoryResponse { category = c })
                    .ToList();

                return distinctCategories;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Data not retrieved for sellerId: {sellerId}, Error: {ex.Message}");
                return Enumerable.Empty<CategoryResponse>();
            }
        }




        public async Task<IEnumerable<ProductDetailsResponse>> GetBySku(string sku)
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("SKU", sku),
                    Builders<BsonDocument>.Filter.Eq("active", true)
                );

                var products = await _GetCotegCollection
                    .Find(filter)
                    .ToListAsync();

                var response = products.Select(p => new ProductDetailsResponse
                {
                    ProductId = p.GetValue("productId", string.Empty).AsString,
                    SKU = p.GetValue("SKU", string.Empty).AsString,
                    Title = p.GetValue("title", string.Empty).AsString,
                    SellerId = p.GetValue("sellerId", string.Empty).AsString,
                    Description = p.GetValue("description", string.Empty).AsString,
                    Category = p.GetValue("category", 0).AsInt32,
                    Color = p.GetValue("color", string.Empty).AsString,
                    Fabric = p.GetValue("fabric", string.Empty).AsString,
                    Fact = p.GetValue("fact", string.Empty).AsString,
                    Size = p.GetValue("size", string.Empty).AsString,
                    Gender = p.GetValue("gender", string.Empty).AsString,
                    Address = p.GetValue("address", string.Empty).AsString,
                    Country = p.GetValue("country", string.Empty).AsString,
                    BannderId = p.GetValue("bannderId", string.Empty).AsString,
                    BannderDiscription = p.GetValue("bannderDiscription", string.Empty).AsString,
                    MakeInIndia = p.GetValue("makeInIndia", false).AsBoolean,
                    Vegan = p.GetValue("vegan", false).AsBoolean,
                    Handmade = p.GetValue("handmade", false).AsBoolean,
                    ProductGST = p.GetValue("productGST", 0.0).AsDouble,
                    ProductAttributes = p.Contains("productAttributes")
                        ? BsonSerializer.Deserialize<IEnumerable<ProductAttribute>>(p["productAttributes"].ToBson())
                        : Enumerable.Empty<ProductAttribute>(),
                    Price = p.GetValue("price", 0).ToString(),
                    SellingPrice = p.GetValue("sellingPrice", 0).ToString(),
                    Delivery = p.Contains("delivery")
                        ? BsonSerializer.Deserialize<ProductDeliveryDetail>(p["delivery"].ToBson())
                        : null,
                    Date = p.GetValue("date", string.Empty).AsString,
                    Active = p.GetValue("active", false).AsBoolean
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Could not find product with SKU {sku}. Error: {ex.Message}");
                return Enumerable.Empty<ProductDetailsResponse>();
            }
        }

        public async Task<IEnumerable<ProductSearchQueryResponse>> GetByText(ProductSearchRequest filter, UrlQueryParameters urlQueryParameters)
        {


            var filterBuilder = Builders<ProductDetails>.Filter;
            var filters = new List<FilterDefinition<ProductDetails>> { filterBuilder.Eq(p => p.active, true) };

            if (!string.IsNullOrEmpty(filter.Text) && filter.searchForTitle)
            {
                var searchText = filter.Text.ToLower().Split(' ');
                if (searchText is not null)
                {
                    foreach (var item in searchText)
                    {
                        filters.Add(filterBuilder.Regex(p => p.title, new BsonRegularExpression(item, "i")));
                    }
                }
                else
                {
                    var searchPattern = filter.Text.ToLower();
                    filters.Add(filterBuilder.Regex(p => p.title, new BsonRegularExpression(searchPattern, "i")));
                }
            }
            else if (!string.IsNullOrEmpty(filter.Text))
            {
                var searchText = filter.Text.ToLower().Split(' ');
                if (searchText is not null)
                {
                    foreach (var item in searchText)
                    {
                        filters.Add(filterBuilder.Regex(p => p.search, new BsonRegularExpression(item, "i")));
                    }
                }
                else
                {
                    var searchPattern = filter.Text.ToLower();
                    filters.Add(filterBuilder.Regex(p => p.search, new BsonRegularExpression(searchPattern, "i")));
                }
            }
            if (!string.IsNullOrEmpty(filter.SellerId))
            {
                filters.Add(filterBuilder.Eq(p => p.sellerId, filter.SellerId.ToUpper()));
            }

            if (filter.Category != 0)
            {
                filters.Add(filterBuilder.Eq(p => p.category, filter.Category));
            }

            if (!string.IsNullOrEmpty(filter.Gender))
            {
                filters.Add(filterBuilder.Eq(p => p.gender, filter.Gender));
            }

            if (filter.CostRange1 != 0 && filter.CostRange2 != 0)
            {
                filters.Add(filterBuilder.Gte(p => p.sellingPrice, filter.CostRange1) &
                            filterBuilder.Lte(p => p.sellingPrice, filter.CostRange2));
            }

            var finalFilter = filterBuilder.And(filters);

            var sortDefinition = Builders<ProductDetails>.Sort.Ascending(p => p.productId);
            if (filter.NewArrival)
            {
                sortDefinition = Builders<ProductDetails>.Sort.Descending(p => p.date);
            }

            try
            {
                var products = await _CreateCollection
                    .Find(finalFilter)
                    .Sort(sortDefinition)
                    .Skip(urlQueryParameters.PageNumber)
                    .Limit(urlQueryParameters.PageSize)
                    .ToListAsync();

                var response = products.Adapt<IEnumerable<ProductSearchQueryResponse>>();
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetByText: {ex.Message}");
                return Enumerable.Empty<ProductSearchQueryResponse>();
            }
        }

        //public async Task<IEnumerable<ProductQueryResponse>> GetBAllseller()
        //{
        //    var queryBuilder = new StringBuilder("SELECT * FROM products p ");
        //    var queryDefinition = new QueryDefinition(queryBuilder.ToString());
        //    var prod = await _cosmosDbFactory.GetAllByQueryAsync<ProductDetails>(queryDefinition);
        //    var response = _mapper.Map<IEnumerable<ProductDetailsResponse>>(prod);
        //    return response;
        //}

        public async Task<IEnumerable<ProductDetailsResponse>> GetAllSeller()
        {
            try
            {
                var products = await _GetCotegCollection
                    .Find(FilterDefinition<BsonDocument>.Empty) // Fetch all documents
                    .ToListAsync();

                var response = products.Select(p => new ProductDetailsResponse
                {
                    ProductId = p.GetValue("productId", string.Empty).AsString,
                    SKU = p.GetValue("SKU", string.Empty).AsString,
                    Title = p.GetValue("title", string.Empty).AsString,
                    SellerId = p.GetValue("sellerId", string.Empty).AsString,
                    Description = p.GetValue("description", string.Empty).AsString,
                    Category = p.GetValue("category", 0).AsInt32,
                    Color = p.GetValue("color", string.Empty).AsString,
                    Fabric = p.GetValue("fabric", string.Empty).AsString,
                    Fact = p.GetValue("fact", string.Empty).AsString,
                    Size = p.GetValue("size", string.Empty).AsString,
                    Gender = p.GetValue("gender", string.Empty).AsString,
                    Address = p.GetValue("address", string.Empty).AsString,
                    Country = p.GetValue("country", string.Empty).AsString,
                    BannderId = p.GetValue("bannderId", string.Empty).AsString,
                    BannderDiscription = p.GetValue("bannderDiscription", string.Empty).AsString,
                    MakeInIndia = p.GetValue("makeInIndia", false).AsBoolean,
                    Vegan = p.GetValue("vegan", false).AsBoolean,
                    Handmade = p.GetValue("handmade", false).AsBoolean,
                    ProductGST = p.GetValue("productGST", 0.0).AsDouble,
                    ProductAttributes = p.Contains("productAttributes")
                        ? BsonSerializer.Deserialize<IEnumerable<ProductAttribute>>(p["productAttributes"].ToBson())
                        : Enumerable.Empty<ProductAttribute>(),
                    Price = p.GetValue("price", 0).ToString(),
                    SellingPrice = p.GetValue("sellingPrice", 0).ToString(),
                    Delivery = p.Contains("delivery")
                        ? BsonSerializer.Deserialize<ProductDeliveryDetail>(p["delivery"].ToBson())
                        : null,
                    Date = p.GetValue("date", string.Empty).AsString,
                    Active = p.GetValue("active", false).AsBoolean
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Could not retrieve products. Error: {ex.Message}");
                return Enumerable.Empty<ProductDetailsResponse>();
            }
        }

        //public async Task<IEnumerable<ProductQueryResponse>> GetByIds(ProductsRequest req)
        //{
        //    var queryBuilder = new StringBuilder("SELECT p.productId,p.SKU,p.title,p.sellerId,p.description,p.category,p.color,p.fabric,p.fact,p.size, p.bannderId,p.bannderDiscription,p.makeInIndia,p.vegan,p.handmade,p.productGST," +
        //        "p.gender,p.address,p.country,p.productAttributes,p.price,p.sellingPrice,p.delivery,p.active " +
        //        "FROM products p " +
        //        "WHERE ");

        //    var parameters = new List<SqlParameter>();

        //    if (req.getAll)
        //    {
        //        queryBuilder.Append("1=1 ");
        //    }
        //    else
        //    {
        //        queryBuilder.Append("p.active = true ");
        //    }

        //    if (!req.productId.IsNullOrEmpty())
        //    {
        //        queryBuilder.Append("AND p.productId = @ProductId ");
        //        parameters.Add(new SqlParameter("@ProductId", req.productId));
        //    }

        //    if (!req.sku.IsNullOrEmpty())
        //    {
        //        queryBuilder.Append("AND p.SKU = @Sku ");
        //        parameters.Add(new SqlParameter("@Sku", req.sku));
        //    }

        //    if (!req.sellerId.IsNullOrEmpty())
        //    {
        //        queryBuilder.Append("AND p.sellerId = @SellerId ");
        //        parameters.Add(new SqlParameter("@SellerId", req.sellerId.ToUpper()));
        //    }

        //    queryBuilder.Append("ORDER BY p.productId");

        //    var queryDefinition = new QueryDefinition(queryBuilder.ToString());

        //    foreach (var parameter in parameters)
        //    {
        //        queryDefinition.WithParameter(parameter.ParameterName, parameter.Value);
        //    }

        //    try
        //    {
        //        var prod = await _cosmosDbFactory.GetAllByQueryAsync<ProductDetails>(queryDefinition);
        //        var response = _mapper.Map<IEnumerable<ProductQueryResponse>>(prod);
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"error in get all {ex}");
        //        return Enumerable.Empty<ProductQueryResponse>();
        //    }
        //}

        public async Task<IEnumerable<ProductDetailsResponse>> GetByIds(ProductsRequest req)
        {
            try
            {
                var filterBuilder = Builders<ProductDetails>.Filter;

                var filter = filterBuilder.Empty; // Initialize with an empty filter to append conditions

                // If `getAll` is true, no additional filters are applied
                if (!req.getAll)
                {
                    filter &= filterBuilder.Eq(p => p.active, true);
                }

                // Add filters based on the request
                if (!string.IsNullOrEmpty(req.productId))
                {
                    filter &= filterBuilder.Eq(p => p.productId, req.productId);
                }

                if (!string.IsNullOrEmpty(req.sku))
                {
                    filter &= filterBuilder.Eq(p => p.SKU, req.sku);
                }

                if (!string.IsNullOrEmpty(req.sellerId))
                {
                    filter &= filterBuilder.Eq(p => p.sellerId, req.sellerId.ToUpper());
                }

                // Fetch the results from MongoDB
                var prod = await _CreateCollection
                    .Find(filter)
                    .SortBy(p => p.productId) // Equivalent to ORDER BY in SQL
                    .ToListAsync();

                // Map the result to ProductQueryResponse
                //var response = prod.Adapt<IEnumerable<ProductDetailsResponse>>();
                List<ProductDetailsResponse> response = new List<ProductDetailsResponse>();
                var (sasURI, sasToken) = await _blobManager.GenerateSASURL(string.Empty, 5, Models.SASResourceLevel.ContainerLevel);
                foreach (ProductDetails item in prod)
                {
                    List<MediaSASURI> lstItems = [];
                    if (item.Media is not null)
                    {
                        foreach (string media in item.Media.imageList)
                        {
                            var mediasas = new MediaSASURI
                            {
                                URI = $"{sasURI}/products/{media}.webp?{sasToken}",
                                ThumbnailURI = $"{sasURI}/products/thumb_{media}.webp?{sasToken}"
                            };
                            lstItems.Add(mediasas);
                        }
                        item.Media.imageUriList = lstItems;
                    }
                    else
                        Debug.WriteLine(item.title + ": " + item.description);
                    response.Add(item.Adapt<ProductDetailsResponse>());
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetByIds: {ex.Message}");
                return Enumerable.Empty<ProductDetailsResponse>();
            }
        }


        //public async Task<IEnumerable<ProductQueryResponse>> GetByIds(ProductsRequest req)
        //{
        //    var sWhereProductid = "";
        //    var sWhereSKU = "";
        //    var sWhereSellerId = "";
        //    var query = "";

        //    IEnumerable<SqlParameter> parameters = Enumerable.Empty<SqlParameter>();

        //    if (!req.productId.IsNullOrEmpty())
        //    {
        //        sWhereProductid = " AND p.productId = @ProductId";
        //        parameters = parameters.Concat(new[] { new SqlParameter("@ProductId", req.productId) });
        //    }
        //    if (!req.sku.IsNullOrEmpty())
        //    {
        //        sWhereSKU = " AND p.SKU = @Sku";
        //        parameters = parameters.Concat(new[] { new SqlParameter("@Sku", req.sku) });
        //    }
        //    if (!req.sellerId.IsNullOrEmpty())
        //    {
        //        sWhereSellerId = " AND p.sellerId = @SellerId";
        //        parameters = parameters.Concat(new[] { new SqlParameter("@SellerId", req.sellerId.ToUpper()) });
        //    }
        //    query = "SELECT p.productId,p.SKU,p.title,p.sellerId,p.description,p.category,p.color,p.fabric,p.fact,p.size," +
        //        "p.gender,p.address,p.country,p.productAttributes,p.price,p.sellingPrice,p.delivery,p.active " +
        //        "FROM products p " +
        //        "WHERE p.active = true " + sWhereProductid + sWhereSKU + sWhereSellerId +
        //        " ORDER BY p.productId ";
        //    if (req.getAll)
        //    {
        //        query = "SELECT p.productId,p.SKU,p.title,p.sellerId,p.description,p.category,p.color,p.fabric,p.fact,p.size," +
        //        "p.gender,p.address,p.country,p.productAttributes,p.price,p.sellingPrice,p.delivery,p.active " +
        //        "FROM products p " +
        //        "WHERE 1=1 " + sWhereProductid + sWhereSKU + sWhereSellerId +
        //        " ORDER BY p.productId ";
        //    }
        //    var queryDefinition = new QueryDefinition(query);

        //    foreach (var parameter in parameters)
        //    {
        //        queryDefinition.WithParameter(parameter.ParameterName, parameter.Value);
        //    }
        //    try
        //    {
        //        var prod = await _cosmosDbFactory.GetAllByQueryAsync<ProductDetails>(queryDefinition);
        //        var response = _mapper.Map<IEnumerable<ProductQueryResponse>>(prod);
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"error in get all {ex}");
        //        return Enumerable.Empty<ProductQueryResponse>();
        //    }
        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sellerIdRequest"></param>
        /// <returns></returns>
        //public async Task<LiteProductsResponse> GetSellerId(SellerIdRequest sellerIdRequest)
        //{
        //    try
        //    {
        //        if (!sellerIdRequest.SKU.IsNullOrEmpty())
        //        {
        //            var query = "SELECT p.sellerId  FROM products p WHERE p.active = true and  p.SKU = @SKU";
        //            var queryDefinition = new QueryDefinition(query)
        //            .WithParameter("@SKU", sellerIdRequest.SKU);
        //            var res = await _cosmosDbFactory.GetAllByQueryAsync<ProductDetails>(queryDefinition).ConfigureAwait(false);
        //            if (res.Count() > 0)
        //                return new LiteProductsResponse { sellerId = res[0].sellerId };
        //            return new LiteProductsResponse { sellerId = null };
        //        }
        //        else
        //        {
        //            var query = "SELECT p.sellerId  FROM products p WHERE p.active = true and  p.productId = @productId Group by p.sellerId";
        //            var queryDefinition = new QueryDefinition(query)
        //            .WithParameter("@productId", sellerIdRequest.productId);
        //            var res = await _cosmosDbFactory.GetAllByQueryAsync<ProductDetails>(queryDefinition).ConfigureAwait(false);
        //            if (res.Count() > 0)
        //                return new LiteProductsResponse { sellerId = res[0].sellerId };
        //            return new LiteProductsResponse { sellerId = null };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"{ex}");
        //        return new LiteProductsResponse { };
        //    }
        //}
        public async Task<LiteProductsResponse> GetSellerId(SellerIdRequest sellerIdRequest)
        {
            try
            {
                if (!string.IsNullOrEmpty(sellerIdRequest.SKU))
                {
                    // Create the filter for SKU
                    var filter = Builders<ProductDetails>.Filter.Eq(p => p.SKU, sellerIdRequest.SKU) &
                                 Builders<ProductDetails>.Filter.Eq(p => p.active, true);

                    // Fetch the first document matching the filter
                    var product = await _CreateCollection
                        .Find(filter)
                        .Project(p => new { p.sellerId })  // Only select the SellerId field
                        .FirstOrDefaultAsync();  // Get the first result (equivalent to LIMIT 1)

                    // Check if product is null and return response accordingly
                    return new LiteProductsResponse { sellerId = product?.sellerId };
                }
                else
                {
                    // Create the filter for productId
                    var filter = Builders<ProductDetails>.Filter.Eq(p => p.productId, sellerIdRequest.productId) &
                                 Builders<ProductDetails>.Filter.Eq(p => p.active, true);

                    // Fetch the first document matching the filter
                    var product = await _CreateCollection
                        .Find(filter)
                        .Project(p => new { p.sellerId })  // Only select the SellerId field
                        .FirstOrDefaultAsync();  // Get the first result (equivalent to GROUP BY and LIMIT 1)

                    // Check if product is null and return response accordingly
                    return new LiteProductsResponse { sellerId = product?.sellerId };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetSellerId: {ex.Message}");
                return new LiteProductsResponse(); // Return an empty response in case of error
            }
        }

        public void Dispose()
        {
#if DEBUG
            Console.WriteLine("yeah, cleanup");
#endif
        }

    }
}
