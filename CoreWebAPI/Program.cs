using Infrastructor;
using Infrastructor.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Application;
using Microsoft.Extensions.DependencyInjection;
using Serilog.AspNetCore;
using Serilog;


var builder = WebApplication.CreateBuilder(args);


var provider = builder.Configuration["Database:Provider"];
var connStr = builder.Configuration["Database:ConnectionString"]!;


builder.Services.AddSingleton<IDatabaseFactory>(sp =>
{
    return provider?.ToLowerInvariant() switch
    {
        "sqlserver" => new SqlServerDatabaseFactory(),
        "postgres" => new PostgresDatabaseFactory(),
        _ => throw new InvalidOperationException($"Unknown provider: {provider}")
    };
});

builder.Host.UseSerilog((context, services, configuration) => configuration
       .ReadFrom.Configuration(context.Configuration)
       .ReadFrom.Services(services)
       .Enrich.FromLogContext());

builder.Services.AddSingleton(sp =>
    new LogNLBigINTRepo(sp.GetRequiredService<IDatabaseFactory>(), connStr));

builder.Services.AddScoped<ShpimentCostStrategyService>();
builder.Services.AddScoped<ShipmentCostStrategyFactory>();

builder.Services.AddScoped<IShipmentCostStrategy, UPSShpimentCostStrategy>();
builder.Services.AddScoped<IShipmentCostStrategy, FedexShipmentCostStrategy>();

// Add services to the container.
builder.Services.AddDbContext<IntegrateDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
//app.UseSerilogRequestLogging();
app.MapControllers();

app.Run();
