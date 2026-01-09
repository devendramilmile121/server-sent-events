using StockPriceTicker.Models;

namespace StockPriceTicker.Services;

public interface IStockService
{
    IAsyncEnumerable<string> GetSimpleStockStream(CancellationToken cancellationToken);
    IAsyncEnumerable<StockQuote> GetStockPriceStream(string symbol, CancellationToken cancellationToken);
    IAsyncEnumerable<object> GetMarketStream(CancellationToken cancellationToken);
}
