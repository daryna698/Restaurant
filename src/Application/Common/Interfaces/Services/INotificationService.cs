using Domain.Dishes;

namespace Application.Common.Interfaces.Services;

public interface INotificationService
{
    Task NotifyDishCreatedAsync(DishId dishId, string dishTitle, CancellationToken cancellationToken);
}