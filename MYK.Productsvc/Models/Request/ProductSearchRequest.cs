namespace Productsvc.Models.Request
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public record ProductSearchRequest
    {
        public string Text { get; set; }
        public bool searchForTitle { get; set; }
        public int CostRange1 { get; set; }
        public int CostRange2 { get; set; }
        public int Category { get; set; }
        public string Gender { get; set; }
        public string SellerId { get; set; }
        public bool NewArrival { get; set; }
    }

    public record Paging
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
