using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MYK.Cqrs;

namespace Productsvc.Models.Response
{
    public record ProductSearchQueryResponse 
    {
        [BsonId] // marks this property as the BSON _id
        [BsonRepresentation(BsonType.ObjectId)]
        public string id { get; set; }
        public string ProductId { get; set; }
        public string SKU { get; set; }
        public string Title { get; set; }
        public string SellerId { get; set; }
        public string Description { get; set; }
    }
}
