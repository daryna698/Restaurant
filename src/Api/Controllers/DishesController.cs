using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Dishes.Commands;
using Domain.Dishes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("dishes")]
[ApiController]
public class DishesController(
    ISender sender,
    IDishQueries dishQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DishDto>>> GetDishes(CancellationToken cancellationToken)
    {
        var dishes = await dishQueries.GetAll(cancellationToken);
        return dishes.Select(DishDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DishDto>> GetDish(Guid id, CancellationToken cancellationToken)
    {
        var dish = await dishQueries.GetById(new DishId(id), cancellationToken);

        return dish.Match<ActionResult<DishDto>>(
            d => DishDto.FromDomainModel(d),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<DishDto>> CreateDish(
        [FromBody] CreateDishDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateDishCommand
        {
            Name = request.Name,
            Price = request.Price,
            WeightGrams = request.WeightGrams,
            IsVegetarian = request.IsVegetarian,
            Category = request.Category
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<DishDto>>(
            d => CreatedAtAction(nameof(GetDish), new { id = d.Id.Value }, DishDto.FromDomainModel(d)),
            e => e.ToObjectResult());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DishDto>> UpdateDish(
        Guid id,
        [FromBody] UpdateDishDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateDishCommand
        {
            DishId = id,
            Name = request.Name,
            Price = request.Price,
            WeightGrams = request.WeightGrams,
            IsVegetarian = request.IsVegetarian,
            Category = request.Category
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<DishDto>>(
            d => DishDto.FromDomainModel(d),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteDish(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteDishCommand { DishId = id }, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}
