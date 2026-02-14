namespace Productsvc.Constants
{
    public static class ServiceConstants
    {
        public static class APIVersion
        {
            public const string v1 = "1.0";
            public const string v2 = "2.0";
        }
        /// <summary>
        /// 
        /// </summary>
        /// 
        public const string BlobConnectionString = "BlobConnectionString";
        public const string SBConnectionString = "SBConnectionString";
        public const string ReadContainerName = "ecomdata";
        public const string WriteContainerName = "tempdata";
        public const string SBTopic = "products";
        public const string SBSubscriptionName = "product-created";
        public const string DatabaseConnectionString = "DbConnectionString";
    }
}
