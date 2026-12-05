using Domain.Ingredients;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IIngredientQueries
{
    Task<IReadOnlyList<Ingredient>> GetAll(CancellationToken cancellationToken);
    Task<Option<Ingredient>> GetById(IngredientId id, CancellationToken cancellationToken);
}