using System.Collections.Generic;
using System.Threading.Tasks;

namespace InaPlatform.BH.Data
{
    /// <summary>
    /// ICosmosDbFactoryBase
    /// </summary>
    public interface ICosmosDbFactoryBase
    {
        /// <summary>
        /// AddAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="newEntity"></param>
        /// <returns></returns>
        Task<T> AddAsync<T>(T newEntity) where T : CosmosBaseEntity;
        /// <summary>
        /// GetAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityId"></param>
        /// <returns></returns>
        Task<T> GetAsync<T>(string entityId) where T : CosmosBaseEntity;
        /// <summary>
        /// UpdateAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<T> UpdateAsync<T>(T entity) where T : CosmosBaseEntity;
        /// <summary>
        /// DeleteAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityId"></param>
        /// <returns></returns>
        Task<T> DeleteAsync<T>(string entityId) where T : CosmosBaseEntity;
        /// <summary>
        /// GetAllAsync
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        Task<IReadOnlyList<T>> GetAllAsync<T>() where T : CosmosBaseEntity;

    }
}
