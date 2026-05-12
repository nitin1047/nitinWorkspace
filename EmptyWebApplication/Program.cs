using EmptyWebApplication;
using Infrastructor;
using Infrastructor.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<IntegrateDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));  
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

int order = new Nitin().Order;
    