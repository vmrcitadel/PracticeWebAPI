using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PracticeWebAPI.Services
{
    public class KafkaListenerService : BackgroundService
    {
        private readonly ILogger<KafkaListenerService> _logger;
        private readonly string _bootstrapServers = "localhost:9092"; // Update as needed
        private readonly string _topic = "test-topic"; // Update as needed
        private readonly string _groupId = "test-group"; // Update as needed

        public KafkaListenerService(ILogger<KafkaListenerService> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _bootstrapServers,
                GroupId = _groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
            consumer.Subscribe(_topic);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var consumeResult = consumer.Consume(stoppingToken);
                        _logger.LogInformation($"Received message: {consumeResult.Message.Value}");
                        // Add your message processing logic here
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Kafka consume error");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Graceful shutdown
            }
            finally
            {
                consumer.Close();
            }
        }
    }
}