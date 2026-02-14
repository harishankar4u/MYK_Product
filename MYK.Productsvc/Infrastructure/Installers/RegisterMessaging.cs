using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Core;

    internal class RegisterMessaging : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddMessagingServices(Configuration);
        }
    }
}
