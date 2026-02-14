using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MYK.Model.Messages;

namespace Productsvc.Infrastructure
{
    using Microsoft.Extensions.Logging;
    using MYK.Core.Extensions;
    using MYK.Infrastructure.Events;
    using MYK.Infrastructure.Events.Interfaces;
    using Productsvc.Constants;
    using Productsvc.Infrastructure.Handlers;
    using System;

    /// <summary>
    /// ServicebusExtenstion
    /// </summary>
    public static class ServicebusExtenstion
    {
        /// <summary>
        /// BindServicebus
        /// </summary>
        /// <param name="app"></param>
        /// <param name="config"></param>
        public static void BindServicebus(this IApplicationBuilder app, IConfiguration config)
        {
            var eventBus = app.ApplicationServices.GetRequiredService<IEventbus>();
            var _sbConnectionString = Environment.GetEnvironmentVariable(ServiceConstants.SBConnectionString).DecodingFromBase64();
            eventBus.Config(_sbConnectionString, ServiceConstants.SBTopic);
            eventBus.Subscribe<ProductCreatedEvent, ProductCreatedEventHandler>(
                        _sbConnectionString, ServiceConstants.SBTopic, ServiceConstants.SBSubscriptionName);

        }

        /// <summary>
        /// AddMessagingServices
        /// </summary>
        /// <param name="services"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public static IServiceCollection AddMessagingServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddServiceBus(config);
            //services.AddTransient<IHostedService, HostedBackgroundService<ProductCreatedEvent>>();
            services.AddTransient<ProductCreatedEventHandler>();

            services.AddHostedService(sp =>
            {
                var consumer = sp.GetRequiredService<IEventConsumer>();
                var logger = sp.GetRequiredService<ILogger<HostedBackgroundService<ProductCreatedEvent>>>();
                var _sbConnectionString = Environment.GetEnvironmentVariable(ServiceConstants.SBConnectionString).DecodingFromBase64();
                return new HostedBackgroundService<ProductCreatedEvent>(
                        consumer, logger,
                        _sbConnectionString,
                        ServiceConstants.SBTopic,
                        ServiceConstants.SBSubscriptionName);
            });
            return services;
        }

    }

}
