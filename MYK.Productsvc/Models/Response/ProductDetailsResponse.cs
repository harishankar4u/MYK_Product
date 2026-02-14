using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MYK.Cqrs;
using Productsvc.Data.Entity;
using System.Collections.Generic;

namespace Productsvc.Models.Response
{
    public record ProductDetailsResponse
    {
        [BsonId] // marks this property as the BSON _id
        [BsonRepresentation(BsonType.ObjectId)]
        public string id { get; set; }
        public string ProductId { get; set; }
        public string SKU { get; set; }
        public string Title { get; set; }
        public string SellerId { get; set; }
        public string Description { get; set; }
        public int Category { get; set; } //clothing 
        public string Color { get; set; }
        public string Fabric { get; set; }
        public string Fact { get; set; } //clothing 
        public string Size { get; set; }
        public string Gender { get; set; } //male female
        public string Address { get; set; }
        public string Country { get; set; }
        public string BannderId { get; set; }
        public string BannderDiscription { get; set; }
        public bool MakeInIndia { get; set; }
        public bool Vegan { get; set; }
        public bool Handmade { get; set; }
        public double ProductGST { get; set; }
        public IEnumerable<ProductAttribute> ProductAttributes { get; set; }
        public Media Media { get; set; }
        public string Price { get; set; }
        public string SellingPrice { get; set; }
        public ProductDeliveryDetail Delivery { get; set; }
        public string Date { get; set; }
        public bool Active { get; set; }
    }
}
