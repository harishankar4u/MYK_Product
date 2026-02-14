namespace Productsvc.Data.Entity
{
    public record SKU 
    {
        public string P_Id { get; set; }
        public string P_Type { get; set; }
        public string P_Material { get; set; }
        public string P_Color { get; set; }
        public string P_Size { get; set; }
    }
}
