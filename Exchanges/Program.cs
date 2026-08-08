using Exchanges.Data.Clients;
using Exchanges.Data.Clients.Binance;
using Exchanges.Data.Clients.Kraken;
using Microsoft.AspNetCore.Authentication.Negotiate;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
    .AddNegotiate();
builder.Services.AddControllers();

builder.Services.AddAuthorization(options =>
{
    // By default, all incoming requests will be authorized according to the default policy.
    options.FallbackPolicy = options.DefaultPolicy;
});

builder.Services.AddHttpClient<BinanceClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Binance:BaseUrl"]!);
});

builder.Services.AddHttpClient<KrakenClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Kraken:BaseUrlKraken"]!);
});

builder.Services.AddHttpClient<BinanceOrderBookClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Binance:BaseUrl"]!);
});

var app = builder.Build();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};


app.Run();
