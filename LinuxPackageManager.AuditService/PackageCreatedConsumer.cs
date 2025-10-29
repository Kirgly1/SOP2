using LinuxPackageManager.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace LinuxPackageManager.AuditService;

public class PackageCreatedConsumer : IConsumer<PackageCreatedEvent>
{
    private readonly ILogger<PackageCreatedConsumer> _logger;

    public PackageCreatedConsumer(ILogger<PackageCreatedConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<PackageCreatedEvent> context)
    {
        var eventMessage = context.Message;
        _logger.LogInformation("Received new package event: PackageId={PackageId}, Name={PackageName}, Version={Version}",
            eventMessage.PackageId,
            eventMessage.PackageName,
            eventMessage.Version);
        
        // TODO: Здесь могла бы быть логика аудита, отправки email и т.д.
        
        return Task.CompletedTask;
    }
}