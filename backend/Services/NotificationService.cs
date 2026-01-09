using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using StockPriceTicker.Models;

namespace StockPriceTicker.Services;

public class NotificationService : INotificationService
{
    private readonly string[] _notifications = new[]
    {
        "Stock alert: AAPL crossed resistance level",
        "Market update: Trading volume increased by 25%",
        "Price alert: TSLA reached your target price",
        "News: Federal Reserve announces interest rate decision",
        "Portfolio update: Daily gains +2.5%"
    };

    public async IAsyncEnumerable<object> GetNotificationStream(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var eventId = 0;

        while (!cancellationToken.IsCancellationRequested)
        {
            eventId++;
            var notification = new Notification(
                eventId,
                _notifications[Random.Shared.Next(_notifications.Length)],
                Random.Shared.Next(0, 2) == 0 ? "info" : "success",
                DateTime.UtcNow
            );

            yield return new SseItem<Notification>(notification, "notification")
            {
                EventId = eventId.ToString()
            };

            await Task.Delay(Random.Shared.Next(5000, 15000), cancellationToken);
        }
    }
}
