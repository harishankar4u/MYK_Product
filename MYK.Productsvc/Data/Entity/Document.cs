namespace Productsvc.Data.Entity
{
    /// <summary>
    /// this for elastic search
    /// </summary>
    public class Document
    {
        public string id { get; set; }
        public string productId { get; set; }
        public string title { get; set; }
        public string search { get; set; }
        // Add other properties as needed
    }
}
