using Application.Common.Interfaces.Queries;
using Domain.Dishes;
using LanguageExt;
using MediatR;

namespace Application.Dishes.Queries;

public record GetDishesQuery : IRequest<IReadOnlyList<Dish>>;

public class GetDishesQueryHandler(IDishQueries dishQueries)
    : IRequestHandler<GetDishesQuery, IReadOnlyList<Dish>>
{
    public async Task<IReadOnlyList<Dish>> Handle(GetDishesQuery request, CancellationToken cancellationToken)
    {
        return await dishQueries.GetAll(cancellationToken);
    }
}

public record GetDishByIdQuery(Guid Id) : IRequest<Option<Dish>>;

public class GetDishByIdQueryHandler(IDishQueries dishQueries)
    : IRequestHandler<GetDishByIdQuery, Option<Dish>>
{
    public async Task<Option<Dish>> Handle(GetDishByIdQuery request, CancellationToken cancellationToken)
    {
        return await dishQueries.GetById(new DishId(request.Id), cancellationToken);
    }
}