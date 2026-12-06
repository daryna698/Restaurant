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
    public async Task<ActionResult<IReadOnlyList<DishDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await dishQueries.GetAll(cancellationToken);
        return Ok(entities.Select(DishDto.FromDomainModel).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DishDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await dishQueries.GetById(new DishId(id), cancellationToken);

        return entity.Match<ActionResult<DishDto>>(
            d => Ok(DishDto.FromDomainModel(d)),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<DishDto>> Create(
        [FromBody] CreateDishDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateDishCommand
        {
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            WeightGrams = request.WeightGrams,
            IsVegetarian = request.IsVegetarian,
            Category = request.Category,
            Attributes = request.Attributes?.ToDomainModel(),
            IngredientIds = request.IngredientIds
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<DishDto>>(
            d => CreatedAtAction(nameof(GetById), new { id = d.Id.Value }, DishDto.FromDomainModel(d)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<DishDto>> Update(
        [FromBody] UpdateDishDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateDishCommand
        {
            DishId = request.Id,
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            WeightGrams = request.WeightGrams,
            IsVegetarian = request.IsVegetarian,
            Category = request.Category,
            Attributes = request.Attributes?.ToDomainModel(),
            IngredientIds = request.IngredientIds
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<DishDto>>(
            d => Ok(DishDto.FromDomainModel(d)),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var input = new DeleteDishCommand
        {
            DishId = id
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<DishImageDto>> UploadImage(
        [FromRoute] Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        await using var stream = file?.OpenReadStream() ?? Stream.Null;

        var input = new UploadDishImageCommand
        {
            DishId = id,
            FileName = file?.FileName ?? string.Empty,
            FileStream = stream
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<DishImageDto>>(
            image => StatusCode(StatusCodes.Status201Created, DishImageDto.FromDomainModel(image)),
            e => e.ToObjectResult());
    }
}
