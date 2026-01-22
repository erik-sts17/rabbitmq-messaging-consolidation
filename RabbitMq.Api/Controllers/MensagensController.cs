using Microsoft.AspNetCore.Mvc;
using RabbitMq.Domain.Interfaces;
using RabbitMq.Domain.Models;

namespace RabbitMq.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MensagensController(IMensagemService service) : ControllerBase
    {
        private readonly IMensagemService _service = service;

        [HttpPost]
        public IActionResult Send(Mensagem mensagem)
        {
            _service.Send(mensagem);
            return Ok();
        }
    }
}