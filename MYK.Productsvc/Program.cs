using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Runtime.InteropServices;

namespace Productsvc.Service
{
    public class Program
    {
        public static readonly string sNamespace = typeof(Program).Namespace;
        public static readonly string ServiceName = sNamespace[(sNamespace.LastIndexOf('.', sNamespace.LastIndexOf('.') - 1) + 1)..];

        /// <summary>
        /// Main
        /// </summary>
        /// <param name="args"></param>
        public static void Main(string[] args)
        {
            var builder = CreateHostBuilder(args).Build();
            var logger = builder.Services.GetService<ILogger<Program>>();
            var host = builder.Services.GetService<IHostEnvironment>();
            try
            {
                logger.LogInformation("Starting web host");
                logger.LogInformation($"MyhraKi {host.ApplicationName}");
                logger.LogInformation($"Runtime: {RuntimeInformation.FrameworkDescription} - {host.EnvironmentName}");
                logger.LogInformation($"Platform: {RuntimeInformation.OSDescription}");
                builder.Run();
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Host unexpectedly terminated");
            }
        }
        /// <summary>
        /// CreateHostBuilder
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static IHostBuilder CreateHostBuilder(string[] args) =>

            Host.CreateDefaultBuilder(args)
                .ConfigureHostConfiguration(configBuilder =>
                    configBuilder.AddJsonFile("appsettings.Logs.json", true, true)
                                 .AddEnvironmentVariables()
                )
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                })
               .UseSerilog((hostingContext, loggerConfig) =>
                    loggerConfig.ReadFrom.Configuration(hostingContext.Configuration)
                );
    }
}
