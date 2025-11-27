using LinuxPackageManager.AuditService;
using MassTransit;
using LinuxPackageManager.Events; 

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PackageCreatedConsumer>();
    x.AddConsumer<PackageDeletedConsumer>();
    x.AddConsumer<UserRatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h => {
            h.Username("guest");
            h.Password("guest");
        });
        
        cfg.ReceiveEndpoint("audit-service-user-rated", e =>
        {
            e.ConfigureConsumer<UserRatedConsumer>(context);

            e.Bind<UserRatedEvent>();
        });

        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();