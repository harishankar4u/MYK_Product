using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Productsvc.Infrastructure.Setup
{
    using MYK.Core;
    using MYK.Core.Constants;

    internal class RegisterApiResources : IServiceRegistration
    {
        public void RegisterAppServices(IServiceCollection services, IConfiguration config)
        {
            var policyConfigs = new HttpClientPolicyConfiguration();
            config.Bind("HttpClientPolicies", policyConfigs);

            var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(policyConfigs.RetryTimeoutInSeconds));

            var retryPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(r => r.StatusCode == HttpStatusCode.NotFound)
                .WaitAndRetryAsync(policyConfigs.RetryCount, _ => TimeSpan.FromMilliseconds(policyConfigs.RetryDelayInMs),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    services.BuildServiceProvider()
                            .GetRequiredService<ILogger<HttpWrapper>>()?
                            .LogError("Delaying for {delay}ms, then making retry: {retry}.", timespan.TotalMilliseconds, retryAttempt);
                });

            var circuitBreakerPolicy = HttpPolicyExtensions
               .HandleTransientHttpError()
               .CircuitBreakerAsync(policyConfigs.MaxAttemptBeforeBreak, TimeSpan.FromSeconds(policyConfigs.BreakDurationInSeconds),
               onBreak: (result, timeSpan, context) =>
               {
                   services.BuildServiceProvider()
                               .GetRequiredService<ILogger<HttpWrapper>>()?
                               .LogError("CircuitBreaker onBreak for {delay}ms", timeSpan.TotalMilliseconds);
               },
              onReset: context =>
              {
                  services.BuildServiceProvider()
                               .GetRequiredService<ILogger<HttpWrapper>>()?
                               .LogError("CircuitBreaker closed again");
              },
              onHalfOpen: () =>
              {
                  services.BuildServiceProvider()
                              .GetRequiredService<ILogger<HttpWrapper>>()?
                              .LogError("CircuitBreaker onHalfOpen");
              });

            var noOpPolicy = Policy.NoOpAsync().AsAsyncPolicy<HttpResponseMessage>();

            ////Register custom Bearer Token Handler. The DelegatingHandler has to be registered as a Transient Service
            //services.AddTransient<ProtectedApiBearerTokenHandler>();

            ////Register a Typed Instance of HttpClientFactory for a Protected Resource
            ////More info see: https://docs.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-3.0

            services.AddHttpClient<IHttpWrapper, HttpWrapper>(client =>
            {
                client.BaseAddress = new Uri(config["ApiResourceBaseUrls:KubernetesApi"]);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(HttpContentMediaTypes.JSON));
            })
            .SetHandlerLifetime(TimeSpan.FromMinutes(policyConfigs.HandlerTimeoutInMinutes))
            //.AddHttpMessageHandler<ProtectedApiBearerTokenHandler>()
            .AddPolicyHandler(request => request.Method == HttpMethod.Get ? retryPolicy : noOpPolicy)
            .AddPolicyHandler(timeoutPolicy)
            .AddPolicyHandler(circuitBreakerPolicy);


            ////Register a Typed Instance of HttpClientFactory for AuthService 
            //services.AddHttpClient<IAuthServerConnect, AuthServerConnect>();

            //// Register the DiscoveryCache in DI and will use the HttpClientFactory to create clients. Cached for 24hrs by default
            //services.AddSingleton<IDiscoveryCache>(r =>
            //{
            //    var factory = r.GetRequiredService<IHttpClientFactory>();
            //    return new DiscoveryCache(config["ApiResourceBaseUrls:AuthServer"], () => factory.CreateClient());
            //});
        }
    }
}


