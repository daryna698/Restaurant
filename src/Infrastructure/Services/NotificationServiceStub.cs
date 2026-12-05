using Application.Common.Interfaces.Services;
using Domain.Dishes;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class NotificationServiceStub(ILogger<NotificationServiceStub> logger) : INotificationService
{
    public Task NotifyDishCreatedAsync(DishId dishId, string dishTitle, CancellationToken cancellationToken)
    {
        logger.LogInformation("Notification sent: new dish '{DishTitle}' created with id {DishId}", dishTitle, dishId);
        return Task.CompletedTask;
    }
}