using MYK.Data;

namespace Productsvc.Models.Response
{
    public record CategoryResponse : CosmosBaseEntity
    {
        public string category { get; set; }
    }
}
