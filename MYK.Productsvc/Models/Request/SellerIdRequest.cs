namespace Productsvc.Models.Request
{
    public record SellerIdRequest
    {
        public string productId { get; set; }
        public string SKU { get; set; }
    }
}
