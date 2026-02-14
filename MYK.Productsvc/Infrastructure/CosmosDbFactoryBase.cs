using InaPlatform.BH.Core;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Serilog;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InaPlatform.BH.Data
{
    /// <summary>
    /// CosmosDbFactoryBase
    /// </summary>
    public class CosmosDbFactoryBase : ICosmosDbFactoryBase
    {
        private readonly IAzureKeyVault _azureKeyVault;
        private readonly CosmosClient _cosmosClient;
        /// <summary>
        /// ConnectionString
        /// </summary>
        public string ConnectionString { get; set; }
        internal CosmosDbConfiguration cosmosDbConfig { get; set; }
        /// <summary>
        /// CosmosDbFactoryBase
        /// </summary>
        /// <param name="azureKeyVault"></param>
        public CosmosDbFactoryBase(IAzureKeyVault azureKeyVault, IOptions<CosmosDbConfiguration> options)
        {
            _azureKeyVault = azureKeyVault;
            ConnectionString = _azureKeyVault.GetConnectionString().Result;
            cosmosDbConfig = options.Value;
            _cosmosClient = new CosmosClient(ConnectionString);
            DatabaseResponse database = _cosmosClient.CreateDatabaseIfNotExistsAsync(cosmosDbConfig.DatabaseName)
                                               .GetAwaiter()
                                               .GetResult();
            database.Database.CreateContainerIfNotExistsAsync(cosmosDbConfig.ContainerName,
            cosmosDbConfig.PartitionKeyPath, 400).GetAwaiter().GetResult();
        }
        /// <summary>
        /// AddAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="newEntity"></param>
        /// <returns></returns>
        public async Task<T> AddAsync<T>(T newEntity) where T : CosmosBaseEntity
        {
            try
            {
                Container container = GetContainer();
                ItemResponse<T> createResponse = await container.CreateItemAsync(newEntity, new PartitionKey(newEntity.id));
                return createResponse;
            }
            catch (CosmosException ex)
            {
                Log.Error($"New entity with ID: {newEntity.id} was not added successfully - error details: {ex.Message}");

                throw;
            }
        }
        /// <summary>
        /// DeleteAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityId"></param>
        /// <returns></returns>
        public async Task<T> DeleteAsync<T>(string entityId) where T : CosmosBaseEntity
        {
            try
            {
                Container container = GetContainer();

                ItemResponse<T> createResponse = await container.DeleteItemAsync<T>(entityId, new PartitionKey(entityId));
                return createResponse;
            }
            catch (CosmosException ex)
            {
                Log.Error($"Entity with ID: {entityId} was not removed successfully - error details: {ex.Message}");
                throw;
            }
        }
        /// <summary>
        /// GetAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityId"></param>
        /// <returns></returns>
        public async Task<T> GetAsync<T>(string entityId) where T : CosmosBaseEntity
        {
            try
            {
                Container container = GetContainer();

                ItemResponse<T> entityResult = await container.ReadItemAsync<T>(entityId, new PartitionKey(entityId));
                return entityResult;
            }
            catch (CosmosException ex)
            {
                Log.Error($"Entity with ID: {entityId} was not retrieved successfully - error details: {ex.Message}");
                throw;
            }
        }
        /// <summary>
        /// UpdateAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<T> UpdateAsync<T>(T entity) where T : CosmosBaseEntity
        {
            try
            {
                Container container = GetContainer();

                ItemResponse<CosmosBaseEntity> entityResult = 
                    await container.ReadItemAsync<CosmosBaseEntity>(entity.id.ToString(), new PartitionKey(entity.id.ToString()));

                if (entityResult != null)
                {
                    await container
                          .ReplaceItemAsync(entity, entity.id.ToString(), new PartitionKey(entity.id.ToString()));
                }
                return entity;
            }
            catch (CosmosException ex)
            {
                Log.Error($"Entity with ID: {entity.id} was not updated successfully - error details: {ex.Message}");
                throw;
            }
        }
        /// <summary>
        /// GetAllAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public async Task<IReadOnlyList<T>> GetAllAsync<T>() where T : CosmosBaseEntity
        {
            try
            {
                Container container = GetContainer();
                FeedIterator<T> queryResultSetIterator = container.GetItemQueryIterator<T>();
                List<T> entities = new();

                using (FeedIterator<T> feedIterator = container.GetItemQueryIterator<T>())
                {
                    while (feedIterator.HasMoreResults)
                    {
                        foreach (var item in await feedIterator.ReadNextAsync())
                        {
                            entities.Add(item);
                        }
                    }
                }

                return entities;

            }
            catch (CosmosException ex)
            {
                Log.Error($"Entities was not retrieved successfully - error details: {ex.Message}");
                throw;
            }
        }
        /// <summary>
        /// GetContainer
        /// </summary>
        /// <returns></returns>
        protected Container GetContainer()
        {
            var database = _cosmosClient.GetDatabase(cosmosDbConfig.DatabaseName);
            var container = database.GetContainer(cosmosDbConfig.ContainerName);
            return container;
        }

    }
}
