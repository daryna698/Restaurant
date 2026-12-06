using Domain.Dishes;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IDishRepository
{
    Task<Option<Dish>> GetById(DishId id, CancellationToken cancellationToken);
    Task<Option<Dish>> GetByTitle(string title, CancellationToken cancellationToken);
    Task<Dish> Add(Dish dish, CancellationToken cancellationToken);
    Task<Dish> Update(Dish dish, CancellationToken cancellationToken);
    Task Delete(Dish dish, CancellationToken cancellationToken);
    Task<DishImage> AddImage(DishImage image, CancellationToken cancellationToken);
    Task<IDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}