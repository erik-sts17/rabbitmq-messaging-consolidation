namespace RabbitMq.Domain.Interfaces
{
    public interface IMensagemRepository
    {
        Task Send(string mensagem);
    }
}