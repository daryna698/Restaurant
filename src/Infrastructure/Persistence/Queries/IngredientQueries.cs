using Application.Common.Interfaces.Queries;
using Domain.Ingredients;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Queries;

public class IngredientQueries(ApplicationDbContext context) : IIngredientQueries
{
    public async Task<IReadOnlyList<Ingredient>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Ingredients
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Ingredient>> GetById(IngredientId id, CancellationToken cancellationToken)
    {
        var entity = await context.Ingredients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Ingredient>.None;
    }
}