using RabbitMq.Domain.Models;

namespace RabbitMq.Domain.Interfaces
{
    public interface IMensagemService
    {
       Task Send(Mensagem mensagem);
    }
}