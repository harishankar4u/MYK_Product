namespace Productsvc.Infrastructure.Configs
{
    using Data.Entity;
    using Mapster;
    using Models.Response;

    /// <summary>
    /// DomainMappingProfiles
    /// </summary>
    public static class DomainMappingProfiles
    {
        /// <summary>
        /// DomainMappingProfiles
        /// </summary>
        public static void ConfigMappings()
        {
            TypeAdapterConfig<ProductDetails, ProductDetailsResponse>.NewConfig()
                .Map(dst => dst.ProductId, src => src.productId)
                .Map(dst => dst.Description, src => src.description)
                .Map(dst => dst.SKU, src => src.SKU)
                .Map(dst => dst.Title, src => src.title)
                .Map(dst => dst.SellerId, src => src.sellerId)
                .Map(dst => dst.Category, src => src.category)
                .Map(dst => dst.Delivery, src => src.delivery)
                .Map(dst => dst.Fabric, src => src.fabric)
                .Map(dst => dst.Fact, src => src.fact)
                .Map(dst => dst.Gender, src => src.gender)
                .Map(dst => dst.Address, src => src.address)
                .Map(dst => dst.Price, src => src.price)
                .Map(dst => dst.SellingPrice, src => src.sellingPrice)
                .Map(dst => dst.ProductAttributes, src => src.productAttributes)
                .Map(dst => dst.Country, src => src.country)
                .Map(dst => dst.Color, src => src.color)
                .Map(dst => dst.Size, src => src.size)
                .Map(dst => dst.Active, src => src.active)
                .Map(dst => dst.BannderId, src => src.bannderId)
                .Map(dst => dst.BannderDiscription, src => src.bannderDiscription)
                .Map(dst => dst.MakeInIndia, src => src.makeInIndia)
                .Map(dst => dst.Vegan, src => src.vegan)
                .Map(dst => dst.Handmade, src => src.handmade)
                .Map(dst => dst.ProductGST, src => src.productGST)
                .Map(dst => dst.Date, src => src.date)
                .Map(dst => dst.Media, src => src.Media);

            TypeAdapterConfig<ProductDetails, ProductSearchQueryResponse>.NewConfig()
                .Map(dst => dst.ProductId, src => src.productId)
                .Map(dst => dst.Description, src => src.description)
                .Map(dst => dst.SKU, src => src.SKU)
                .Map(dst => dst.Title, src => src.title)
                .Map(dst => dst.SellerId, src => src.sellerId);

            //TypeAdapterConfig<Document, ProductDetailsResponse>.NewConfig()
            //    .Map(dst => dst.SKU, src => src.id)
            //    .Map(dst => dst.ProductId, src => src.productId)
            //    .Map(dst => dst.Title, src => src.title);


        }
    }
}
