using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Productsvc.Infrastructure.Installers
{
    using MYK.Core;
    using MYK.Data;

    internal class RegisterDatabase : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            //Register database config options to access it from the library
            //services.AddCosomsDatabase(Configuration);
        }
    }
}
