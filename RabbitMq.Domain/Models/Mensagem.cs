namespace RabbitMq.Domain.Models
{
    public class Mensagem
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
    }
}