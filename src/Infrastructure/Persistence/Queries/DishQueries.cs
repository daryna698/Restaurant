using Application.Common.Interfaces.Queries;
using Domain.Dishes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Queries;

public class DishQueries(ApplicationDbContext context) : IDishQueries
{
    public async Task<IReadOnlyList<Dish>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Dishes
            .AsNoTracking()
            .Include(x => x.Ingredients)
            .ThenInclude(x => x.Ingredient)
            .Include(x => x.Images)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Dish>> GetById(DishId id, CancellationToken cancellationToken)
    {
        var entity = await context.Dishes
            .AsNoTracking()
            .Include(x => x.Ingredients)
            .ThenInclude(x => x.Ingredient)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Dish>.None;
    }
}