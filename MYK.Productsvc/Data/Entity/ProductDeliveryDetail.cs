using Newtonsoft.Json;
using System;
namespace Productsvc.Data.Entity
{
    public record ProductDeliveryDetail
    {
        [JsonProperty("cashOnDelivery")]

        public string cashOnDelivery { get; set; }
        [JsonProperty("returnable")]

        public string returnable { get; set; }
        [JsonProperty("refundable")]
        public string refundable { get; set; }
    }
}
