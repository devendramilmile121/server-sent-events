using System.Net.ServerSentEvents;
using StockPriceTicker.Services;

namespace StockPriceTicker.Endpoints;

public static class StockEndpoints
{
    public static IEndpointRouteBuilder MapStockEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/stocks")
            .WithTags("Stocks");

        // Simple string-based stock price stream
        group.MapGet("/simple", (
            IStockService stockService,
            CancellationToken cancellationToken) =>
        {
            return TypedResults.ServerSentEvents(
                stockService.GetSimpleStockStream(cancellationToken));
        })
        .WithName("GetSimpleStockStream")
        .WithSummary("Get simple text-based stock price stream");

        // Typed stock price stream with single stock
        group.MapGet("/json", (
            IStockService stockService,
            string symbol = "AAPL",
            CancellationToken cancellationToken = default) =>
        {
            return TypedResults.ServerSentEvents(
                stockService.GetStockPriceStream(symbol, cancellationToken),
                eventType: "stockPrice");
        })
        .WithName("GetStockPriceStream")
        .WithSummary("Get JSON stock price stream for a specific symbol");

        return endpoints;
    }
}
