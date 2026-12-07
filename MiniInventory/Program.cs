using MiniInventory.Endpoints;
using MiniInventory.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.MapProductEndpoints();

app.Run();

public partial class Program { }
