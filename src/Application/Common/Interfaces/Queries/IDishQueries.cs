using Domain.Dishes;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IDishQueries
{
    Task<IReadOnlyList<Dish>> GetAll(CancellationToken cancellationToken);
    Task<Option<Dish>> GetById(DishId id, CancellationToken cancellationToken);
}