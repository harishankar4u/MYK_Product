using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.Collections.Generic;
namespace Productsvc.Data.Entity
{
    [BsonIgnoreExtraElements]
    public record ProductDetails //: CosmosBaseEntity
    {
        [BsonId] // marks this property as the BSON _id
        [BsonRepresentation(BsonType.ObjectId)]
        public string id { get; set; }
        public string productId { get; set; }
        public string SKU { get; set; }
        public string sellerId { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public int category { get; set; } //clothing 
        public string color { get; set; } //sku color 
        public string fabric { get; set; } //sku fabric 
        public string fact { get; set; } //product fact
        public string size { get; set; } //sku size
        public string gender { get; set; } //male female
        public string address { get; set; } 
        public string country { get; set; }
        public string bannderId { get; set; }
        public string bannderDiscription { get; set; }
        public bool makeInIndia { get; set; }
        public bool vegan { get; set; }
        public bool handmade { get; set; }
        public double productGST { get; set; }
        public IEnumerable<ProductAttribute> productAttributes { get; set; }
        public Media Media { get; set; }
        public int price { get; set; }
        public int sellingPrice { get; set; }
        public ProductDeliveryDetail delivery { get; set; }
        public string search { get; set; }
        public string date { get; set; }
        public bool active { get; set; } = true;
    }
}
