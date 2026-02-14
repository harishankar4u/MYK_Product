using MYK.Core;
using MYK.Core.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Productsvc.Infrastructure.Installers
{
    internal class RegisterHttpWrapper : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHttpClientFactory(Configuration);
        }
    }
}
