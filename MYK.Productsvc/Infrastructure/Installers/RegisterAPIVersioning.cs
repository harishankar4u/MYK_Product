using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Core;

    internal class RegisterAPIVersioning : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            services.AddApiVersioning(ver => { ver.ReportApiVersions = true; ver.UseApiBehavior = false; });
        }
    }
}
