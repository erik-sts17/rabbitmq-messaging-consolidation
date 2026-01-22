using Newtonsoft.Json;
using RabbitMq.Domain.Interfaces;
using RabbitMq.Domain.Models;

namespace RabbitMq.Application.Services
{
    public class MensagemService(IMensagemRepository repository) : IMensagemService
    {
        private readonly IMensagemRepository _repository = repository;

        public async Task Send(Mensagem mensagem)
        {
            await _repository.Send(JsonConvert.SerializeObject(mensagem));
        }
    }
}