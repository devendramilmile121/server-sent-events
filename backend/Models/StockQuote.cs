namespace StockPriceTicker.Models;

public record StockQuote(
    string Symbol,
    decimal Price,
    decimal Change,
    decimal ChangePercent,
    long Volume,
    DateTime Timestamp,
    string Trend)
{
    public static StockQuote Create(string symbol, decimal currentPrice, decimal previousPrice)
    {
        var change = currentPrice - previousPrice;
        var changePercent = previousPrice != 0 ? (change / previousPrice) * 100 : 0;
        var trend = change switch
        {
            > 0 => "Up",
            < 0 => "Down",
            _ => "Neutral"
        };

        return new StockQuote(
            symbol,
            currentPrice,
            change,
            changePercent,
            Random.Shared.NextInt64(1000000, 10000000),
            DateTime.UtcNow,
            trend
        );
    }
}
