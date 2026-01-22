using System.Text;
using Microsoft.Extensions.Options;
using RabbitMq.Domain.Interfaces;
using RabbitMq.Infra.Factories;
using RabbitMq.Infra.Options;
using RabbitMQ.Client;

namespace RabbitMq.Infra.Repositories
{
    public class MensagemRepository(IOptions<QueueOptions> options, IRabbitConnectionFactory factory) : IMensagemRepository
    {
        private readonly QueueOptions _options = options.Value;
        private readonly IRabbitConnectionFactory _factory = factory;

        public Task Send(string mensagem)
        {
            using var connection = _factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: _options.Name,
                                 durable: _options.Durable,
                                 exclusive: _options.Exclusive,
                                 autoDelete: _options.AutoDelete,
                                 arguments: null);

            channel.BasicPublish(exchange: string.Empty,
                                           routingKey: _options.Name,
                                           basicProperties: null,
                                           body: Encoding.UTF8.GetBytes(mensagem));

            return Task.CompletedTask;
        }
    }
}