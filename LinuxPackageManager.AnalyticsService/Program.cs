using LinuxPackageManager.AnalyticsService.Services;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var serviceName = "AnalyticsService";
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(serviceName))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddGrpcClientInstrumentation();
            
        tracing.AddZipkinExporter(zipkin =>
        {
            var zipkinUrl = builder.Configuration["Zipkin:Endpoint"] ?? "http://localhost:9411/api/v2/spans";
            zipkin.Endpoint = new Uri(zipkinUrl);
        });
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddRuntimeInstrumentation();
        metrics.AddPrometheusExporter();
    });

var app = builder.Build();

app.MapGrpcService<AnalyticsGrpcService>();
app.UseOpenTelemetryPrometheusScrapingEndpoint(); // Метрики

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");

app.Run();