using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Ingredients;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Ingredients;
using Xunit;

namespace Api.Tests.Integration.Ingredients;

public class IngredientsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Ingredient _firstTestIngredient;
    private readonly Ingredient _secondTestIngredient;
    private readonly string _ingredientsRoute;

    public IngredientsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestIngredient = IngredientsTestData.FirstTestIngredient();
        _secondTestIngredient = IngredientsTestData.SecondTestIngredient();
        _ingredientsRoute = "ingredients";
    }

    [Fact]
    public async Task ShouldCreateIngredient()
    {
        // Arrange
        var request = new CreateIngredientDto(_firstTestIngredient.Name);

        // Act
        var response = await Client.PostAsJsonAsync(_ingredientsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<IngredientDto>();
        responseDto.Should().NotBeNull();

        var dbIngredient = await Context.Ingredients
            .FirstOrDefaultAsync(x => x.Id == new IngredientId(responseDto!.Id));

        dbIngredient.Should().NotBeNull();
        dbIngredient!.Name.Should().Be(_firstTestIngredient.Name);
    }

    [Fact]
    public async Task ShouldNotCreateIngredientBecauseNameAlreadyTaken()
    {
        // Arrange
        var request = new CreateIngredientDto(_secondTestIngredient.Name);

        // Act
        var response = await Client.PostAsJsonAsync(_ingredientsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbIngredient = await Context.Ingredients
            .SingleAsync(x => x.Name == _secondTestIngredient.Name);
        dbIngredient.Id.Should().Be(_secondTestIngredient.Id);
    }

    [Fact]
    public async Task ShouldNotCreateIngredientBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateIngredientDto(string.Empty);

        // Act
        var response = await Client.PostAsJsonAsync(_ingredientsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var count = await Context.Ingredients.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldGetIngredientById()
    {
        // Act
        var response = await Client.GetAsync($"{_ingredientsRoute}/{_secondTestIngredient.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<IngredientDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestIngredient.Id.Value);
        responseDto.Name.Should().Be(_secondTestIngredient.Name);
    }

    [Fact]
    public async Task ShouldNotGetIngredientBecauseNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_ingredientsRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Ingredients.AddAsync(_secondTestIngredient);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Ingredients.RemoveRange(Context.Ingredients);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}