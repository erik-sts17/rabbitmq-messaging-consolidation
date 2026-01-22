using RabbitMQ.Client;

namespace RabbitMq.Infra.Factories
{
    public interface IRabbitConnectionFactory
    {
        IConnection CreateConnection();
    }
}
