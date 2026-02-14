using System.Text.Json.Serialization;
namespace InaPlatform.BH.Data
{
    /// <summary>
    /// CosmosBaseEntity
    /// </summary>
    public abstract record CosmosBaseEntity
    {
        [JsonPropertyName("id")]
        public string id { get; set; }
    }
}
