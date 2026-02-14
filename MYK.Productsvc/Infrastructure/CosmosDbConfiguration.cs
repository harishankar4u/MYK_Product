namespace InaPlatform.BH.Data
{
    /// <summary>
    /// CosmosDbConfiguration
    /// </summary>
    public record CosmosDbConfiguration
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public string ContainerName { get; set; }
        public string PartitionKeyPath { get; set; }

    }
}
