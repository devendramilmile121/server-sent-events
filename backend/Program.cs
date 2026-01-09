using StockPriceTicker.Configuration;
using StockPriceTicker.Endpoints;
using StockPriceTicker.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddCorsConfiguration(builder.Configuration);
builder.Services.AddApplicationServices();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseCors(CorsConfiguration.PolicyName);

// Map API endpoints
app.MapStockEndpoints();
app.MapMarketEndpoints();
app.MapNotificationEndpoints();

app.Run();
