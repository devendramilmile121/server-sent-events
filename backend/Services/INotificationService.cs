using StockPriceTicker.Models;

namespace StockPriceTicker.Services;

public interface INotificationService
{
    IAsyncEnumerable<object> GetNotificationStream(CancellationToken cancellationToken);
}
