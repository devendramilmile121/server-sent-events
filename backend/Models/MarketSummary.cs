namespace StockPriceTicker.Models;

public record MarketSummary(
    long TotalVolume,
    int ActiveTraders,
    string MarketStatus,
    DateTime Timestamp
);
