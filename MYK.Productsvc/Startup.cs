using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Productsvc.Service
{
    using Microsoft.AspNetCore.Diagnostics.HealthChecks;
    using MYK.Core.Constants;
    using MYK.Core.Extensions;
    using MYK.Infrastructure;

    public class Startup
    {
        private readonly string elasticSearchUser;
        private readonly string elasticSearchPassword;
        private readonly string elasticIpAddress;
        private readonly string _index;
        public IConfiguration Configuration { get; }
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
//            elasticIpAddress = Environment.GetEnvironmentVariable("ElasticIPAddress").DecodingFromBase64();
//#if DEBUG
//            Console.WriteLine(elasticIpAddress);
//#endif
//            elasticSearchUser = Environment.GetEnvironmentVariable("ElasticUser").DecodingFromBase64();
//#if DEBUG
//            Console.WriteLine(elasticSearchUser);
//#endif
//            elasticSearchPassword = Environment.GetEnvironmentVariable("ElasticPassWord").DecodingFromBase64();
//#if DEBUG
//            Console.WriteLine(elasticSearchPassword);
//#endif
//            _index = configuration["ElasticSearch:Index"];
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddHostedService<BGWorker>();  //for background worker.
            // needed to load configuration from appsettings.json
            services.AddOptions();
            //Register services in Installers folder
            services.AddServicesInAssembly(Configuration, typeof(Startup));
            //services.AddSingleton<IElasticClient>(s =>
            //{
            //    var settings = new ConnectionSettings(new Uri(elasticIpAddress))
            //        .DefaultIndex(_index)
            //        //.DefaultMappingFor<MyDocument>(x=>x.IndexName("products"))
            //        .ServerCertificateValidationCallback((o, certificate, chain, errors) => false)
            //        .ServerCertificateValidationCallback(CertificateValidations.AllowAll)
            //        //.CertificateFingerprint("<FingerPrint>")
            //        .BasicAuthentication(elasticSearchUser, elasticSearchPassword)// Replace with your Elasticsearch username and password
            //        .DisableDirectStreaming() // Disable product check;
            //        //.EnableApiVersioningHeader()
            //    ;
            //    return new ElasticClient(settings);
            //});
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
          // app.BindServicebus(Configuration);
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseHttpsRedirection();

            }
            else
            {
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            //Enable Swagger and SwaggerUI
            app.UseSwagger(Configuration);

            //Enable AutoWrapper.Core
            //More info see: https://github.com/proudmonkey/AutoWrapper
            //app.UseApiResponseAndExceptionWrapper(new AutoWrapperOptions { IsDebug = true, UseApiProblemDetailsException = true });

            //Enable AspNetCoreRateLimit
            app.UseIpRateLimiting();
            // enable global exception handler
            //
            // commented to check the deployment error.
            //app.UseCustomExceptionHandler();
            //
            app.UseRouting();
            //Enable CORS
            app.UseCors(AppConstants.AllowSpecificOrigins);

            //Adds authenticaton middleware to the pipeline so authentication will be performed automatically on each request to host
            app.UseAuthentication();

            //Adds authorization middleware to the pipeline to make sure the Api endpoint cannot be accessed by anonymous clients
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHealthChecks("/health", new HealthCheckOptions()
                {
                    AllowCachingResponses = false
                });
            });
        }
    }
}
