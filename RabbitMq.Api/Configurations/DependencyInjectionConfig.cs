using RabbitMq.Application.Services;
using RabbitMq.Domain.Interfaces;
using RabbitMq.Infra.Factories;
using RabbitMq.Infra.Options;
using RabbitMq.Infra.Repositories;

namespace RabbitMq.Api.Configurations
{
    public static class DependencyInjectionConfig
    {
        public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration) 
        {
            services.AddScoped<IMensagemService, MensagemService>();
            services.AddScoped<IMensagemRepository, MensagemRepository>();
            services.AddSingleton<IRabbitConnectionFactory, RabbitConnectionFactory>();
            services.Configure<QueueOptions>(configuration.GetSection("RabbitMq:Queue"));
        }
    }
}