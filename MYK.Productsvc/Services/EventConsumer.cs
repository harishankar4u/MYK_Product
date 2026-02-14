using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Productsvc.Services
{
    using InaPlatform.BH.Core;
    using InaPlatform.BH.Infrastructure.Events.Interfaces;
    using InaPlatform.BH.Model.Messages;

    public class EventConsumer : AzureKeyVault, IEventConsumer
    {
        private readonly ServiceBusClient _client;
        private List<ServiceBusProcessor> _processors = new();
        private readonly IServiceProvider _serviceProvider;
        private readonly ServiceBusAdministrationClient _adminClient;
        private readonly IEventSubscriptionsManager _eventSubscriptionsManager;
        private readonly string _sbConnectionString;
        private readonly string _sbTopicName;
        private readonly string _sbSubscriptionNames;
        private readonly ILogger<EventConsumer> _logger;

        public EventConsumer(IOptions<KeyVaultSettings> options, IServiceProvider serviceProvider,
            IEventSubscriptionsManager eventSubscriptionsManager, IConfiguration config,
            ILogger<EventConsumer> logger) : base(options)
        {
            _sbConnectionString = GetVaultValue(config.GetSection("ServiceBusSettings:SBConnectionString").Value).Result;
            _sbTopicName = config.GetSection("ServiceBusSettings:Topics").Value;
            _sbSubscriptionNames = config.GetSection("ServiceBusSettings:Subscription").Value;
            _client = new ServiceBusClient(_sbConnectionString);
            _serviceProvider = serviceProvider;
            _eventSubscriptionsManager = eventSubscriptionsManager;
            _adminClient = new ServiceBusAdministrationClient(_sbConnectionString);
            _logger = logger;
        }

        public async Task UnSubscribeAsync()
        {

            var ruleProperties = await GetRuleProperties(_sbTopicName, _sbSubscriptionNames);
            var msg = $"Removing the rules/filters from topic:{_sbTopicName} & subscription:{_sbSubscriptionNames}";
#if DEBUG   
            _logger.LogInformation(msg);
#endif 
            Console.WriteLine(msg);
            await RemoveFilters(_sbTopicName, _sbSubscriptionNames, ruleProperties);
            _processors.ForEach(async p =>
            {
                await p.CloseAsync();
            });
            await _client.DisposeAsync();
        }

        public async Task RegisterMessageReceivedAsync()
        {
            ServiceBusProcessorOptions serviceBusProcessorOptions = new() { AutoCompleteMessages = false };

            var processors = _client.CreateProcessor(_sbTopicName, _sbSubscriptionNames, serviceBusProcessorOptions);
            processors.ProcessMessageAsync += MessageReceivedAsync;
            processors.ProcessErrorAsync += ProcessErrorAsync;
            await processors.StartProcessingAsync();
            _processors.Add(processors);

            var ruleProperties = await GetRuleProperties(_sbTopicName, _sbSubscriptionNames);
            await RemoveFilters(_sbTopicName, _sbSubscriptionNames, ruleProperties);
            await AddFilters("EventNameFilter", "EventName = 'OrderPaymentReceivedEvent'");
        }

        private async Task MessageReceivedAsync(ProcessMessageEventArgs arg)
        {
            var @event = arg.Message.Body.ToObjectFromJson<OrderPaymentReceivedEvent>();
            var handlerTypes = _eventSubscriptionsManager.GetHandlersForEvent(@event.EventName, _sbSubscriptionNames);
            foreach (var handlerType in handlerTypes)
            {
                dynamic handlerInstance = _serviceProvider.GetService(handlerType);
                await handlerInstance?.HandleAsync(@event);
            }
            await arg.CompleteMessageAsync(arg.Message);
        }

        private Task ProcessErrorAsync(ProcessErrorEventArgs arg)
        {
            // log or do something
            var msg = $"Something went wrong while mapping the events : {arg.Exception.Message}";
#if DEBUG   
            _logger.LogInformation(msg);
#endif 
            Console.WriteLine(msg);
            return Task.CompletedTask;
        }

        private async Task<List<RuleProperties>> GetRuleProperties(string topicName, string subscriptionName)
        {
            try
            {
                var rules = _adminClient.GetRulesAsync(topicName, subscriptionName);
                var ruleProperties = new List<RuleProperties>();
                await foreach (var rule in rules) { ruleProperties.Add(rule); }
                return ruleProperties;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return null;
        }

        private async Task RemoveFilters(string topicName, string subscriptionNames, List<RuleProperties> ruleProperties)
        {
            try
            {
                foreach (var rule in ruleProperties)
                {
                    await _adminClient.DeleteRuleAsync(topicName, subscriptionNames, rule.Name);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private async Task AddFilters(string ruleName, string customSQLFilter)
        {
            CreateRuleOptions createRuleOptions = new()
            {
                Name = ruleName,
                Filter = new SqlRuleFilter(customSQLFilter)
            };
            await _adminClient.CreateRuleAsync(_sbTopicName, _sbSubscriptionNames, createRuleOptions);
        }

        Task IEventConsumer.SubscribeAsync<T>()
        {
            throw new NotImplementedException();
        }
    }
}
