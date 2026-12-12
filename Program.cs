using Microsoft.EntityFrameworkCore;
using ProductsApi.Data;
using Serilog;


Log.Logger = new LoggerConfiguration()
                 .MinimumLevel.Information() // Records Information , Warning , Error and fatal events
                 .Enrich.FromLogContext() // Adds contextual properties to log events
                 .WriteTo.Console() //Displays logs in the terminal
                 .WriteTo.File("logs/products-api-.log",rollingInterval : RollingInterval.Day).CreateLogger();


//It loads configuration , logging and the dependency injection infrastructure
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(); // Makes serilog the application's logging provier

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext> (options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();

app.UseSerilogRequestLogging(); // automatically logs http request information

app.MapControllers();

app.Run();


