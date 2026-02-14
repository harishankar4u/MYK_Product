using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Auth.Extensions;
    using MYK.Core;

    internal class RegisterDefaultServices : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHttpContextAccessor();
            services.AddCustomAuthentication(Configuration);
            services.AddSingleton(Configuration);
        }
    }
}
