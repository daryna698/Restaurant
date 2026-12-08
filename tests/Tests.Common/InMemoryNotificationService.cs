using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;
using Domain.Dishes;

namespace Tests.Common;

public record SentNotification(DishId DishId, string DishTitle);

public class InMemoryNotificationService : INotificationService
{
    private readonly ConcurrentBag<SentNotification> _notifications = [];

    public IReadOnlyCollection<SentNotification> Notifications => _notifications.ToArray();

    public Task NotifyDishCreatedAsync(DishId dishId, string dishTitle, CancellationToken cancellationToken)
    {
        _notifications.Add(new SentNotification(dishId, dishTitle));
        return Task.CompletedTask;
    }

    public void Clear()
    {
        _notifications.Clear();
    }
}