using Application.Common.Interfaces.Repositories;
using Domain.Ingredients;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class IngredientRepository(ApplicationDbContext context) : IIngredientRepository
{
    public async Task<Option<Ingredient>> GetById(IngredientId id, CancellationToken cancellationToken)
    {
        var entity = await context.Ingredients
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Ingredient>.None;
    }

    public async Task<Option<Ingredient>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Ingredients
            .FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower(), cancellationToken);

        return entity ?? Option<Ingredient>.None;
    }

    public async Task<IReadOnlyList<Ingredient>> GetByIds(
        IEnumerable<IngredientId> ids,
        CancellationToken cancellationToken)
    {
        var idList = ids.Distinct().ToList();

        return await context.Ingredients
            .Where(x => idList.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<Ingredient> Add(Ingredient ingredient, CancellationToken cancellationToken)
    {
        await context.Ingredients.AddAsync(ingredient, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return ingredient;
    }
}