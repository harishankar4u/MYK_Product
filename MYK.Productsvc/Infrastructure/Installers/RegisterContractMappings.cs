using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Core;
    using Productsvc.Contracts;
    using Productsvc.Data.DataManager;
    using Productsvc.Services;

    internal class RegisterContractMappings : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration config)
        {
            //Register Interface Mappings for Repositories
            services.AddTransient<IProductManager, ProductManager>();
            services.AddTransient<IBlobStorage, BlobStorageService>();
            services.AddTransient<IImageService, ImageService>();
            services.AddTransient<IProductGenService, ProductGenService>();
            services.AddTransient<IBlobManager, BlobManager>();
        }
    }
}
