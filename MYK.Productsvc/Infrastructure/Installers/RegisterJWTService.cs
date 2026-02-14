using Microsoft.Extensions.Configuration;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Auth.Extensions;
    using MYK.Core;
    using Microsoft.Extensions.DependencyInjection;

    internal class RegisterJWTService : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddJWTService(Configuration);
        }
    }
}
