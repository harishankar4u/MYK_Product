namespace Productsvc.Models.Request
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public record ProductsRequest
    {
        public bool getAll { get; set; }
        public string productId { get; set; }
        public string sku { get; set; }
        public string sellerId { get; set; }
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

}
