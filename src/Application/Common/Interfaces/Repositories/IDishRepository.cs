using Domain.Dishes;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IDishRepository
{
    Task<Option<Dish>> GetById(DishId id, CancellationToken cancellationToken);
    Task<Option<Dish>> GetByName(string name, CancellationToken cancellationToken);
    Task<Dish> Add(Dish dish, CancellationToken cancellationToken);
    Task<Dish> Update(Dish dish, CancellationToken cancellationToken);
    Task Delete(Dish dish, CancellationToken cancellationToken);
}