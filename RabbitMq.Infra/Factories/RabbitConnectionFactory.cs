using Microsoft.Extensions.Options;
using RabbitMq.Infra.Options;
using RabbitMQ.Client;

namespace RabbitMq.Infra.Factories
{
    public class RabbitConnectionFactory(IOptions<QueueOptions> options) : IRabbitConnectionFactory
    {
        private readonly QueueOptions _options = options.Value;

        public IConnection CreateConnection()
        {
            var factory = new ConnectionFactory
            {
                HostName = _options.HostName
            };

            return factory.CreateConnection();
        }
    }
}