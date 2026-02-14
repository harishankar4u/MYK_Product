using Microsoft.Extensions.Configuration;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Core;
    using MYK.Data;
    using Microsoft.Extensions.DependencyInjection;

    internal class RegisterRedisCache : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddRedis(Configuration);
        }
    }
}
