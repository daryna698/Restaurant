using Application.Common.Interfaces.Repositories;
using Domain.Dishes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class DishRepository(ApplicationDbContext context) : IDishRepository
{
    public async Task<Option<Dish>> GetById(DishId id, CancellationToken cancellationToken)
    {
        var entity = await context.Dishes
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Dish>.None;
    }

    public async Task<Option<Dish>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Dishes
            .FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower(), cancellationToken);

        return entity ?? Option<Dish>.None;
    }

    public async Task<Dish> Add(Dish dish, CancellationToken cancellationToken)
    {
        await context.Dishes.AddAsync(dish, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return dish;
    }

    public async Task<Dish> Update(Dish dish, CancellationToken cancellationToken)
    {
        context.Dishes.Update(dish);
        await context.SaveChangesAsync(cancellationToken);
        return dish;
    }

    public async Task Delete(Dish dish, CancellationToken cancellationToken)
    {
        context.Dishes.Remove(dish);
        await context.SaveChangesAsync(cancellationToken);
    }
}