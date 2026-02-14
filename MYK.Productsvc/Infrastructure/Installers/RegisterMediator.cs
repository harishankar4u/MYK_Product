using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Core;
    using MYK.Cqrs;
    using Productsvc.Service;

    internal class RegisterMediator : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddMediator(typeof(Startup));
        }
    }
}
