using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Dishes;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories;

public class DishRepository(ApplicationDbContext context) : IDishRepository
{
    public async Task<Option<Dish>> GetById(DishId id, CancellationToken cancellationToken)
    {
        var entity = await context.Dishes
            .Include(x => x.Ingredients)
                .ThenInclude(x => x.Ingredient)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Dish>.None;
    }

    public async Task<Option<Dish>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Dishes
            .FirstOrDefaultAsync(x => x.Title.ToLower() == title.ToLower(), cancellationToken);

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
        if (context.Entry(dish).State == EntityState.Detached)
        {
            context.Dishes.Update(dish);
        }

        await context.SaveChangesAsync(cancellationToken);
        return dish;
    }

    public async Task Delete(Dish dish, CancellationToken cancellationToken)
    {
        context.Dishes.Remove(dish);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<DishImage> AddImage(DishImage image, CancellationToken cancellationToken)
    {
        await context.DishImages.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return image;
    }

    public async Task<IDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        return new EfDbTransaction(transaction);
    }

    private sealed class EfDbTransaction(IDbContextTransaction transaction) : IDbTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken)
            => transaction.CommitAsync(cancellationToken);

        public Task RollbackAsync(CancellationToken cancellationToken)
            => transaction.RollbackAsync(cancellationToken);

        public ValueTask DisposeAsync()
            => transaction.DisposeAsync();
    }
}
