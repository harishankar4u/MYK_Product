namespace Productsvc.Infrastructure.Handlers
{
    using MYK.Infrastructure.Events.Interfaces;
    using MYK.Model.Messages;
    using Microsoft.Extensions.Logging;
    using Productsvc.Models.Request;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Productsvc.Contracts;

    /// <summary>
    /// Background worker handler, subscribed to ProductUpdatedEvent
    /// Performs order creation and sends a notification indicating the order status.
    /// </summary>
    public class ProductCreatedEventHandler : IEventHandler<ProductCreatedEvent>
    {
        private readonly ILogger<ProductCreatedEventHandler> _logger;
        private readonly IBlobStorage _blobStorage;
        /// <summary>
        /// ProductCreatedEventHandler
        /// </summary>
        public ProductCreatedEventHandler(IBlobStorage blobStorage,
            ILogger<ProductCreatedEventHandler> logger)
        {
            _logger = logger;
            _blobStorage = blobStorage;
        }
        /// <summary>
        /// HandleAsync
        /// </summary>
        /// <param name="event"></param>
        /// <returns></returns>
        public async Task HandleAsync(ProductCreatedEvent @event)
        {
#if DEBUG
            Console.WriteLine("Event trigger");
#endif
            _logger.LogInformation("Event trigger");
            List<string> responseLst;

            if (@event == null) throw new ArgumentNullException(nameof(@event));
            try
            {
                responseLst = @event.ImageList;
                foreach (var filename in responseLst)
                {
                    var request = new ConvertBlobRequest()
                    {
                        FileNameWithExtension = filename,
                        FileCategory = "products"
                    };
                    
                    await _blobStorage.ConvertImage(request);
                }
                if(@event.VideoList.Count > 0)
                {
                    responseLst = @event.VideoList;
                    foreach (var filename in responseLst)
                    {
                        if (!string.IsNullOrEmpty(filename))
                        {
                            var request = new ConvertBlobRequest()
                            {
                                FileNameWithExtension = filename,
                                FileCategory = "products"
                            };
                            await _blobStorage.ConvertVideo(request);
                        }
                    }
                }
                var msg = $"ProductCreated event : has been processed.";
                _logger.LogInformation(msg);
                Console.WriteLine(msg);
                await Task.CompletedTask;

            }
            catch (Exception exp)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                var msg = $"Subscription event : ProductCreatedEvent did not process. Check for deadletter queue and logs.\n{exp.InnerException}";
                _logger.LogError(msg);
                Console.WriteLine(msg);
                Console.ResetColor();
                await Task.FromException(exp);
            }
        }
    }
}
