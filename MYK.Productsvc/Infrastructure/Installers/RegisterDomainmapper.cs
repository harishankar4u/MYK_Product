using Mapster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MYK.Core;
using Productsvc.Infrastructure.Configs;
namespace Ordersvc.Infrastructure.Installers
{


    internal class RegisterDomainmapper : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddMapster();
            DomainMappingProfiles.ConfigMappings();
        }
    }
}
