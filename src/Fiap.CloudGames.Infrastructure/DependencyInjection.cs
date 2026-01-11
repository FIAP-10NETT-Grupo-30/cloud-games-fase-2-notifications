using System.Reflection;
using Fiap.CloudGames.Domain.Email.Interfaces;
using Fiap.CloudGames.Infrastructure.Email.Services;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fiap.CloudGames.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration, 
        Assembly applicationAssembly,
        Type[]? consumerCommandTypes = null,
        Type[]? consumerEventTypes = null)
    {
        services.AddSingleton<IEmailService, ConsoleEmailService>();

        var notificationsCommandsQueue = configuration["Queues:Notifications:Commands"] ?? throw new InvalidOperationException("Notifications commands queue not configured.");
        var notificationsEventsQueue = configuration["Queues:Notifications:Events"] ?? throw new InvalidOperationException("Notifications events queue not configured.");

        consumerCommandTypes = consumerCommandTypes?.Where(t => typeof(IConsumer).IsAssignableFrom(t)).ToArray() ?? [];
        consumerEventTypes = consumerEventTypes?.Where(t => typeof(IConsumer).IsAssignableFrom(t)).ToArray() ?? [];

        services.AddMassTransit(x =>
        {
            // Descobre automaticamente os Consumers na camada de Application
            x.AddConsumers(applicationAssembly);

            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitHost = configuration["RabbitMq:HostName"] ?? "localhost";
                var rabbitUser = configuration["RabbitMq:UserName"] ?? "guest";
                var rabbitPass = configuration["RabbitMq:Password"] ?? "guest";

                cfg.Host(rabbitHost, "/", h =>
                {
                    h.ConnectionName("Fiap.CloudGames.Notifications.Worker");
                    h.Username(rabbitUser);
                    h.Password(rabbitPass);
                });

                cfg.ReceiveEndpoint(notificationsCommandsQueue, e =>
                {
                    foreach (var consumerType in consumerCommandTypes)
                    {
                        if (!typeof(IConsumer).IsAssignableFrom(consumerType))
                            throw new InvalidOperationException($"Type {consumerType.FullName} is not a MassTransit consumer.");

                        e.ConfigureConsumer(context, consumerType);
                    }
                });
                
                cfg.ReceiveEndpoint(notificationsEventsQueue, e =>
                {
                    foreach (var consumerType in consumerEventTypes)
                    {
                        if (!typeof(IConsumer).IsAssignableFrom(consumerType))
                            throw new InvalidOperationException($"Type {consumerType.FullName} is not a MassTransit consumer.");

                        e.ConfigureConsumer(context, consumerType);
                    }
                });
            });
        });

        services.AddHealthChecks();
    }
}
