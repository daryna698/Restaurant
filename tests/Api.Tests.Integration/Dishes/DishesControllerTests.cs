using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Dishes;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Dishes;
using Xunit;

namespace Api.Tests.Integration.Dishes;

public class DishesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Dish _firstTestDish;
    private readonly Dish _secondTestDish;
    private readonly Dish _thirdTestDish;
    private readonly string _createDishRoute;
    private readonly string _updateDishRoute;
    private readonly string _deleteDishRoute;

    public DishesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestDish = DishesTestData.FirstTestDish();
        _secondTestDish = DishesTestData.SecondTestDish();
        _thirdTestDish = DishesTestData.ThirdTestDish();

        _createDishRoute = "dishes";
        _updateDishRoute = $"dishes/{_secondTestDish.Id}";
        _deleteDishRoute = $"dishes/{_secondTestDish.Id}";
    }

    [Fact]
    public async Task ShouldCreateDish()
    {
        // Arrange
        var request = new CreateDishDto(
            Name: _firstTestDish.Name,
            Price: _firstTestDish.Price,
            WeightGrams: _firstTestDish.WeightGrams,
            IsVegetarian: _firstTestDish.IsVegetarian,
            Category: _firstTestDish.Category);

        // Act
        var response = await Client.PostAsJsonAsync(_createDishRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<DishDto>();
        responseDto.Should().NotBeNull();

        var dbDish = await Context.Dishes
            .FirstOrDefaultAsync(x => x.Id == new DishId(responseDto!.Id));

        dbDish.Should().NotBeNull();
        dbDish!.Name.Should().Be(_firstTestDish.Name);
        dbDish.Price.Should().Be(_firstTestDish.Price);
        dbDish.WeightGrams.Should().Be(_firstTestDish.WeightGrams);
        dbDish.IsVegetarian.Should().Be(_firstTestDish.IsVegetarian);
        dbDish.Category.Should().Be(_firstTestDish.Category);
    }

    [Fact]
    public async Task ShouldNotCreateDishBecauseNameAlreadyTaken()
    {
        // Arrange
        var request = new CreateDishDto(
            Name: _secondTestDish.Name,
            Price: _secondTestDish.Price,
            WeightGrams: _secondTestDish.WeightGrams,
            IsVegetarian: _secondTestDish.IsVegetarian,
            Category: _secondTestDish.Category);

        // Act
        var response = await Client.PostAsJsonAsync(_createDishRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbDish = await Context.Dishes
            .SingleAsync(x => x.Name == _secondTestDish.Name);
        dbDish.Id.Should().Be(_secondTestDish.Id);
    }

    [Fact]
    public async Task ShouldNotCreateDishBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateDishDto(
            Name: "Ab", // менше мінімальних 3 символів
            Price: -10m, // менше 0.01
            WeightGrams: 0, // менше 1 грама
            IsVegetarian: true,
            Category: DishCategory.Soup);

        // Act
        var response = await Client.PostAsJsonAsync(_createDishRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dishesCount = await Context.Dishes.CountAsync();
        dishesCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldUpdateDish()
    {
        // Arrange
        var request = new UpdateDishDto(
            Name: _thirdTestDish.Name,
            Price: _thirdTestDish.Price,
            WeightGrams: _thirdTestDish.WeightGrams,
            IsVegetarian: _thirdTestDish.IsVegetarian,
            Category: _thirdTestDish.Category);

        // Act
        var response = await Client.PutAsJsonAsync(_updateDishRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<DishDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestDish.Id.Value);

        var dbDish = await Context.Dishes
            .FirstOrDefaultAsync(x => x.Id == _secondTestDish.Id);

        dbDish.Should().NotBeNull();
        dbDish!.Name.Should().Be(_thirdTestDish.Name);
        dbDish.Price.Should().Be(_thirdTestDish.Price);
        dbDish.WeightGrams.Should().Be(_thirdTestDish.WeightGrams);
        dbDish.IsVegetarian.Should().Be(_thirdTestDish.IsVegetarian);
        dbDish.Category.Should().Be(_thirdTestDish.Category);
    }

    [Fact]
    public async Task ShouldNotUpdateDishBecauseNameAlreadyTaken()
    {
        // Arrange: додаємо другий запис у базу, щоб спробувати зайняти його ім'я під час оновлення
        await Context.Dishes.AddAsync(_firstTestDish);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = new UpdateDishDto(
            Name: _firstTestDish.Name,
            Price: _thirdTestDish.Price,
            WeightGrams: _thirdTestDish.WeightGrams,
            IsVegetarian: _thirdTestDish.IsVegetarian,
            Category: _thirdTestDish.Category);

        // Act
        var response = await Client.PutAsJsonAsync(_updateDishRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var firstDbDish = await Context.Dishes.SingleAsync(x => x.Id == _firstTestDish.Id);
        var secondDbDish = await Context.Dishes.SingleAsync(x => x.Id == _secondTestDish.Id);

        firstDbDish.Name.Should().Be(_firstTestDish.Name);
        secondDbDish.Name.Should().Be(_secondTestDish.Name);
    }

    [Fact]
    public async Task ShouldNotUpdateDishBecauseDishNotFound()
    {
        // Arrange
        var nonExistentRoute = $"dishes/{Guid.NewGuid()}";
        var request = new UpdateDishDto(
            Name: _thirdTestDish.Name,
            Price: _thirdTestDish.Price,
            WeightGrams: _thirdTestDish.WeightGrams,
            IsVegetarian: _thirdTestDish.IsVegetarian,
            Category: _thirdTestDish.Category);

        // Act
        var response = await Client.PutAsJsonAsync(nonExistentRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteDish()
    {
        // Act
        var response = await Client.DeleteAsync(_deleteDishRoute);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbDish = await Context.Dishes
            .FirstOrDefaultAsync(x => x.Id == _secondTestDish.Id);
        dbDish.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteDishBecauseDishNotFound()
    {
        // Arrange
        var nonExistentRoute = $"dishes/{Guid.NewGuid()}";

        // Act
        var response = await Client.DeleteAsync(nonExistentRoute);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var existingDish = await Context.Dishes
            .FirstOrDefaultAsync(x => x.Id == _secondTestDish.Id);
        existingDish.Should().NotBeNull();
    }

    public async Task InitializeAsync()
    {
        await Context.Dishes.AddAsync(_secondTestDish);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Dishes.RemoveRange(Context.Dishes);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}