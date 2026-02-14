using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Core;
    using MYK.Core.Extensions;

    internal class RegisterCORS : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddCORS(Configuration);
        }
    }
}
