using StockPriceTicker.Services;

namespace StockPriceTicker.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IStockService, StockService>();
        services.AddSingleton<INotificationService, NotificationService>();

        return services;
    }
}
