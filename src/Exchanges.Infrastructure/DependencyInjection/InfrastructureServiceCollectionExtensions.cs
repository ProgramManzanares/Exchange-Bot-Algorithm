using Exchanges.Application.Abstractions;
using Exchanges.Infrastructure.ExternalServices.Binance;
using Exchanges.Infrastructure.ExternalServices.Kraken;
using Exchanges.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Exchanges.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddHttpClient<BinanceClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["Binance:BaseUrl"]!);
        });

        services.AddHttpClient<BinanceOrderBookClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["Binance:BaseUrl"]!);
        });

        services.AddHttpClient<KrakenClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["Kraken:BaseUrlKraken"]!);
        });

        return services;
    }
}
