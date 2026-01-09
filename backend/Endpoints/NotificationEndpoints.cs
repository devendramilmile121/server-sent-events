using StockPriceTicker.Services;

namespace StockPriceTicker.Endpoints;

public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/notifications")
            .WithTags("Notifications");

        // Notifications stream
        group.MapGet("", (
            INotificationService notificationService,
            CancellationToken cancellationToken) =>
        {
            return TypedResults.ServerSentEvents(
                notificationService.GetNotificationStream(cancellationToken));
        })
        .WithName("GetNotificationStream")
        .WithSummary("Get real-time notification stream");

        return endpoints;
    }
}
