using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ZapX.Shared;

namespace ZapX.Worker
{
    class DequeueBackgroudService : BackgroundService
    {
        private readonly ILogger<DequeueBackgroudService> logger;
        private readonly IModel model;
        IMessageProcessor processor;
        
        public DequeueBackgroudService(IModel model, IMessageProcessor processor, ILogger<DequeueBackgroudService> logger)
        {
            this.logger = logger;
            this.model = model;
            this.processor = processor;
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            EventingBasicConsumer consumer = new EventingBasicConsumer(model);
            consumer.Received += (sender, ea) =>
            {
                var message = Encoding.UTF8.GetString(ea.Body.Span);
                logger.LogInformation($"Dequeued from RabbitMQ - DeliveryTag:{ea.DeliveryTag},Redelivered: {ea.Redelivered},msg: {message}");
                try
                {
                    processor.ProcessMessage(message).Wait();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"Exception in processing");
                }
                model.BasicAck(ea.DeliveryTag, false);
            };
            model.BasicConsume(queue:QueueConfig.QueueName,
                                    autoAck: false,
                                    consumer: consumer);
            logger.LogInformation($"{nameof(ExecuteAsync)} - Started listening on {QueueConfig.QueueName}");
            return Task.CompletedTask;
        }
    }
}