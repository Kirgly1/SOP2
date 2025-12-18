using LinuxPackageManager.AuditService;
using LinuxPackageManager.Events;
using MassTransit;
using Microsoft.AspNetCore.Builder;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

var serviceName = "AuditService";
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(serviceName))
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation();
        metrics.AddPrometheusExporter();
    });

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PackageCreatedConsumer>();
    x.AddConsumer<PackageDeletedConsumer>();
    x.AddConsumer<UserRatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitHost = builder.Configuration["RabbitMq:Host"] ?? "localhost";
        
        cfg.Host(rabbitHost, "/", h => {
            h.Username("guest");
            h.Password("guest");
        });
        
        cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));

        cfg.ReceiveEndpoint("audit-service-user-rated", e =>
        {
            e.ConfigureConsumer<UserRatedConsumer>(context);

            e.Bind<UserRatedEvent>(); 
        });

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();
app.UseOpenTelemetryPrometheusScrapingEndpoint();

app.Run();