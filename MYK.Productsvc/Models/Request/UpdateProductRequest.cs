using Productsvc.Data.Entity;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Productsvc.Models
{
    public record UpdateProductRequest
    {
        [JsonPropertyName("ProductId")]
        public string ProductId { get; set; }
        [JsonPropertyName("SKU")]
        public string SKU { get; set; }
        [JsonPropertyName("Country")]
        public string Country { get; set; }
        [JsonPropertyName("SellerId")]
        public string SellerId { get; set; }
        [JsonPropertyName("Title")]
        public string Title { get; set; }
        [JsonPropertyName("Size")]
        public string Size { get; set; }
        [JsonPropertyName("Color")]
        public string Color { get; set; }
        [JsonPropertyName("Fabric")]
        public string Fabric { get; set; }
        [JsonPropertyName("Description")]
        public string Description { get; set; }
        [JsonPropertyName("Category")]
        public int Category { get; set; }
        [JsonPropertyName("Fact")]
        public string Fact { get; set; }
        [JsonPropertyName("Gender")]
        public string Gender { get; set; }
        [JsonPropertyName("Address")]
        public string Address { get; set; }
        [JsonPropertyName("BannderId")]
        public string BannderId { get; set; }
        [JsonPropertyName("BannderDiscription")]
        public string BannderDiscription { get; set; }
        [JsonPropertyName("MakeInIndia")]
        public bool MakeInIndia { get; set; }
        [JsonPropertyName("Vegan")]
        public bool Vegan { get; set; }
        [JsonPropertyName("Handmade")]
        public bool Handmade { get; set; }
        [JsonPropertyName("ProductGST")]
        public double ProductGST { get; set; }
        [JsonPropertyName("ProductAttributes")]
        public IEnumerable<ProductAttribute> ProductAttributes { get; set; }
        [JsonPropertyName("Price")]
        public int Price { get; set; }
        [JsonPropertyName("SellingPrice")]
        public int SellingPrice { get; set; }
        [JsonPropertyName("Delivery")]
        public ProductDeliveryDetail Delivery { get; set; }
        [JsonPropertyName("Active")]
        public bool Active { get; set; } = true;
    }
}
