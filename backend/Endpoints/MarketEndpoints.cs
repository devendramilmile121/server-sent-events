using StockPriceTicker.Services;

namespace StockPriceTicker.Endpoints;

public static class MarketEndpoints
{
    public static IEndpointRouteBuilder MapMarketEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/market")
            .WithTags("Market");

        // Multiple stocks streaming with different event types
        group.MapGet("/stream", (
            IStockService stockService,
            CancellationToken cancellationToken) =>
        {
            return TypedResults.ServerSentEvents(
                stockService.GetMarketStream(cancellationToken));
        })
        .WithName("GetMarketStream")
        .WithSummary("Get real-time market data stream with stock prices and market summary");

        return endpoints;
    }
}
