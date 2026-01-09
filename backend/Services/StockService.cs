using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using StockPriceTicker.Models;

namespace StockPriceTicker.Services;

public class StockService : IStockService
{
    private readonly Dictionary<string, decimal> _stocks = new()
    {
        ["AAPL"] = 150.0m,
        ["GOOGL"] = 140.0m,
        ["MSFT"] = 380.0m,
        ["AMZN"] = 175.0m,
        ["TSLA"] = 245.0m,
        ["META"] = 450.0m
    };

    public async IAsyncEnumerable<string> GetSimpleStockStream(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var basePrice = 150.0m;
        while (!cancellationToken.IsCancellationRequested)
        {
            var change = (decimal)(Random.Shared.NextDouble() * 4 - 2);
            basePrice += change;
            yield return $"AAPL: ${basePrice:F2}";
            await Task.Delay(2000, cancellationToken);
        }
    }

    public async IAsyncEnumerable<StockQuote> GetStockPriceStream(
        string symbol,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var currentPrice = 150.0m;

        while (!cancellationToken.IsCancellationRequested)
        {
            var previousPrice = currentPrice;
            var change = (decimal)(Random.Shared.NextDouble() * 4 - 2);
            currentPrice += change;

            yield return StockQuote.Create(symbol, currentPrice, previousPrice);
            await Task.Delay(2000, cancellationToken);
        }
    }

    public async IAsyncEnumerable<object> GetMarketStream(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var eventId = 0;

        while (!cancellationToken.IsCancellationRequested)
        {
            // Send stock updates
            foreach (var stock in _stocks.Keys.ToList())
            {
                var previousPrice = _stocks[stock];
                var change = (decimal)(Random.Shared.NextDouble() * 4 - 2);
                _stocks[stock] += change;

                eventId++;
                yield return new SseItem<object>(
                    StockQuote.Create(stock, _stocks[stock], previousPrice),
                    "stockPrice"
                )
                {
                    EventId = eventId.ToString()
                };

                await Task.Delay(1000, cancellationToken);
            }

            // Send market summary every cycle
            eventId++;
            var summary = new MarketSummary(
                Random.Shared.NextInt64(50000000, 100000000),
                Random.Shared.Next(10000, 50000),
                "Open",
                DateTime.UtcNow
            );

            yield return new SseItem<object>(summary, "marketSummary")
            {
                EventId = eventId.ToString()
            };

            await Task.Delay(3000, cancellationToken);
        }
    }
}
