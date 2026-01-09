namespace StockPriceTicker.Models;

public record Notification(
    int Id,
    string Message,
    string Type,
    DateTime Timestamp
);
