using Microsoft.EntityFrameworkCore;
using ProductsApi.Data;
using Serilog;
using Serilog.Extensions.Hosting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;


Log.Logger = new LoggerConfiguration()
                 .MinimumLevel.Information() // Records Information , Warning , Error and fatal events
                 .Enrich.FromLogContext() // Adds contextual properties to log events
                 .WriteTo.Console() //Displays logs in the terminal
                 .WriteTo.File("logs/products-api-.log",rollingInterval : RollingInterval.Day).CreateLogger();


//It loads configuration , logging and the dependency injection infrastructure
var builder = WebApplication.CreateBuilder(args);

var serviceName = "ProductsApi";

builder.Services.AddOpenTelemetry()
                //Identify the application producing telemetry
                .ConfigureResource(resource => resource
                   .AddService(
                    serviceName : serviceName,
                    serviceVersion : "1.0.0"
                   )
                )
                .WithTracing(tracing => tracing
                   .AddAspNetCoreInstrumentation()
                   .AddHttpClientInstrumentation()
                   .AddConsoleExporter()
                )

                .WithMetrics(metrics => metrics
                  .AddAspNetCoreInstrumentation()
                  .AddHttpClientInstrumentation()
                  .AddRuntimeInstrumentation()
                  .AddConsoleExporter()
                );

builder.Host.UseSerilog(); // Makes serilog the application's logging provier

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext> (options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";

    options.EnrichDiagnosticContext = (diagnosticContext,httpContext) =>
    {
        diagnosticContext.Set(
            "RequestHost",
            httpContext.Request.Host.Value
        );

        diagnosticContext.Set(
            "RequestScheme",
            httpContext.Request.Scheme
        );
    };
}
);

app.MapControllers();

app.Run();


