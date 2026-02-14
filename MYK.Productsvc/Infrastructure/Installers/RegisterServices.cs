using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Productsvc.Infrastructure.Installers
{
    using InaPlatform.BH.Core;
    using InaPlatform.BH.Core.Extensions;
    using InaPlatform.BH.Cqrs;
    using InaPlatform.BH.Infrastructure;
    using Productsvc.Service;
    /// <summary>
    /// RegisterServices
    /// </summary>
    internal class RegisterServices : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration Configuration)
        {
            //Register kevault config options to access it from the library
            services.AddKeyVault(Configuration);

            //Register Swagger & its config options 
            services.AddSwagger(Configuration, typeof(Startup));
            services.AddAutoMapper(typeof(Startup));
            services.AddCORS(Configuration);
            services.AddMediator(typeof(Startup));

            //Register MVC/Web API, NewtonsoftJson and add FluentValidation Support
            _ = services.AddControllers(options =>
            {
                options.Filters.Add(typeof(HttpGlobalExceptionFilter));
                options.Filters.Add(typeof(ValidateModelStateFilter));
            })
            .AddNewtonsoftJson(ops => { ops.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore; })
            .AddFluentValidation(fv => { fv.RunDefaultMvcValidationAfterFluentValidationExecutes = false; });
            services.AddApiVersioning(ver => { ver.ReportApiVersions = true; ver.UseApiBehavior = false; });

            services.AddHttpContextAccessor();
            services.AddSingleton(Configuration);
        }
    }
}

