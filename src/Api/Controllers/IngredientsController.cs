using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Ingredients.Commands;
using Domain.Ingredients;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("ingredients")]
[ApiController]
public class IngredientsController(
    ISender sender,
    IIngredientQueries ingredientQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IngredientDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await ingredientQueries.GetAll(cancellationToken);
        return Ok(entities.Select(IngredientDto.FromDomainModel).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await ingredientQueries.GetById(new IngredientId(id), cancellationToken);

        return entity.Match<ActionResult<IngredientDto>>(
            i => Ok(IngredientDto.FromDomainModel(i)),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<IngredientDto>> Create(
        [FromBody] CreateIngredientDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateIngredientCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<IngredientDto>>(
            i => CreatedAtAction(nameof(GetById), new { id = i.Id.Value }, IngredientDto.FromDomainModel(i)),
            e => e.ToObjectResult());
    }
}
