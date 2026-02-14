using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Core;

    internal class RegisterKeyvault : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            //Register kevault config options to access it from the library
            services.AddKeyVault(Configuration);
        }
    }
}
