using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using Productsvc.Service;
    using MYK.Core;
    using MYK.Infrastructure;

    internal class RegisterSwagger : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            //Register Swagger & its config options 
            services.AddSwagger(Configuration, typeof(Startup));
        }
    }
}
