using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Dishes;
using Domain.Ingredients;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Dishes;
using Tests.Data.Ingredients;
using Xunit;

namespace Api.Tests.Integration.Dishes;

public class DishesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Ingredient _firstIngredient;
    private readonly Ingredient _secondIngredient;
    private readonly Dish _firstTestDish;
    private readonly Dish _secondTestDish;
    private readonly Dish _thirdTestDish;
    private readonly string _dishesRoute;

    public DishesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstIngredient = IngredientsTestData.FirstTestIngredient();
        _secondIngredient = IngredientsTestData.SecondTestIngredient();

        _firstTestDish = DishesTestData.FirstTestDish([_firstIngredient.Id]);
        _secondTestDish = DishesTestData.SecondTestDish([_firstIngredient.Id]);
        _thirdTestDish = DishesTestData.ThirdTestDish([_secondIngredient.Id]);

        _dishesRoute = "dishes";
    }

    [Fact]
    public async Task ShouldGetAllDishesWithIngredients()
    {
        // Act
        var response = await Client.GetAsync(_dishesRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dishes = await response.Content.ReadFromJsonAsync<List<DishDto>>();
        dishes.Should().NotBeNull();
        dishes!.Should().ContainSingle(x => x.Id == _secondTestDish.Id.Value);

        var returnedDish = dishes.Single(x => x.Id == _secondTestDish.Id.Value);
        returnedDish.Ingredients.Should().ContainSingle(i => i.Id == _firstIngredient.Id.Value);
    }

    [Fact]
    public async Task ShouldCreateDish()
    {
        // Arrange
        var request = new CreateDishDto(
            Title: _firstTestDish.Title,
            Description: _firstTestDish.Description,
            Price: _firstTestDish.Price,
            WeightGrams: _firstTestDish.WeightGrams,
            IsVegetarian: _firstTestDish.IsVegetarian,
            Category: _firstTestDish.Category,
            Attributes: DishAttributesDto.FromDomainModel(_firstTestDish.Attributes),
            IngredientIds: [_firstIngredient.Id.Value, _secondIngredient.Id.Value]);

        // Act
        var response = await Client.PostAsJsonAsync(_dishesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<DishDto>();
        responseDto.Should().NotBeNull();

        var createdId = new DishId(responseDto!.Id);
        var dbDish = await Context.Dishes
            .Include(x => x.Ingredients)
            .FirstOrDefaultAsync(x => x.Id == createdId);

        dbDish.Should().NotBeNull();
        dbDish!.Title.Should().Be(_firstTestDish.Title);
        dbDish.Description.Should().Be(_firstTestDish.Description);
        dbDish.Price.Should().Be(_firstTestDish.Price);
        dbDish.Attributes.Calories.Should().Be(_firstTestDish.Attributes.Calories);
        dbDish.Attributes.CookingTimeMinutes.Should().Be(_firstTestDish.Attributes.CookingTimeMinutes);
        dbDish.Attributes.SpicyLevel.Should().Be(_firstTestDish.Attributes.SpicyLevel);
        dbDish.Ingredients.Should().HaveCount(2);

        NotificationService.Notifications
            .Should().Contain(n => n.DishId == createdId && n.DishTitle == _firstTestDish.Title);
    }

    [Fact]
    public async Task ShouldNotCreateDishBecauseIngredientNotFound()
    {
        // Arrange
        var missingIngredientId = Guid.NewGuid();
        var request = new CreateDishDto(
            Title: _firstTestDish.Title,
            Description: _firstTestDish.Description,
            Price: _firstTestDish.Price,
            WeightGrams: _firstTestDish.WeightGrams,
            IsVegetarian: _firstTestDish.IsVegetarian,
            Category: _firstTestDish.Category,
            Attributes: DishAttributesDto.FromDomainModel(_firstTestDish.Attributes),
            IngredientIds: [_firstIngredient.Id.Value, missingIngredientId]);

        // Act
        var response = await Client.PostAsJsonAsync(_dishesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(missingIngredientId.ToString());
    }

    [Fact]
    public async Task ShouldNotCreateDishBecauseTitleAlreadyTaken()
    {
        // Arrange
        var request = new CreateDishDto(
            Title: _secondTestDish.Title,
            Description: _secondTestDish.Description,
            Price: _secondTestDish.Price,
            WeightGrams: _secondTestDish.WeightGrams,
            IsVegetarian: _secondTestDish.IsVegetarian,
            Category: _secondTestDish.Category,
            Attributes: DishAttributesDto.FromDomainModel(_secondTestDish.Attributes),
            IngredientIds: [_firstIngredient.Id.Value]);

        // Act
        var response = await Client.PostAsJsonAsync(_dishesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbDish = await Context.Dishes
            .SingleAsync(x => x.Title == _secondTestDish.Title);
        dbDish.Id.Should().Be(_secondTestDish.Id);
    }

    [Fact]
    public async Task ShouldNotCreateDishBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateDishDto(
            Title: "Ab",
            Description: "No",
            Price: -5m,
            WeightGrams: 0,
            IsVegetarian: true,
            Category: DishCategory.Soup,
            Attributes: null,
            IngredientIds: []);

        // Act
        var response = await Client.PostAsJsonAsync(_dishesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dishesCount = await Context.Dishes.CountAsync();
        dishesCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldUpdateDishAndResyncIngredients()
    {
        // Arrange: замінюємо _firstIngredient на _secondIngredient
        var request = new UpdateDishDto(
            Id: _secondTestDish.Id.Value,
            Title: _thirdTestDish.Title,
            Description: _thirdTestDish.Description,
            Price: _thirdTestDish.Price,
            WeightGrams: _thirdTestDish.WeightGrams,
            IsVegetarian: _thirdTestDish.IsVegetarian,
            Category: _thirdTestDish.Category,
            Attributes: DishAttributesDto.FromDomainModel(_thirdTestDish.Attributes),
            IngredientIds: [_secondIngredient.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(_dishesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbDish = await Context.Dishes
            .Include(x => x.Ingredients)
            .FirstOrDefaultAsync(x => x.Id == _secondTestDish.Id);

        dbDish.Should().NotBeNull();
        dbDish!.Title.Should().Be(_thirdTestDish.Title);
        dbDish.Description.Should().Be(_thirdTestDish.Description);
        dbDish.Price.Should().Be(_thirdTestDish.Price);
        dbDish.UpdatedAt.Should().NotBeNull();
        dbDish.Ingredients.Should().ContainSingle(x => x.IngredientId == _secondIngredient.Id);
        dbDish.Ingredients.Should().NotContain(x => x.IngredientId == _firstIngredient.Id);
    }

    [Fact]
    public async Task ShouldNotUpdateDishBecauseIngredientNotFound()
    {
        // Arrange
        var request = new UpdateDishDto(
            Id: _secondTestDish.Id.Value,
            Title: _thirdTestDish.Title,
            Description: _thirdTestDish.Description,
            Price: _thirdTestDish.Price,
            WeightGrams: _thirdTestDish.WeightGrams,
            IsVegetarian: _thirdTestDish.IsVegetarian,
            Category: _thirdTestDish.Category,
            Attributes: DishAttributesDto.FromDomainModel(_thirdTestDish.Attributes),
            IngredientIds: [Guid.NewGuid()]);

        // Act
        var response = await Client.PutAsJsonAsync(_dishesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbDish = await Context.Dishes
            .Include(x => x.Ingredients)
            .SingleAsync(x => x.Id == _secondTestDish.Id);

        dbDish.Title.Should().Be(_secondTestDish.Title);
        dbDish.Ingredients.Should().ContainSingle(x => x.IngredientId == _firstIngredient.Id);
    }

    [Fact]
    public async Task ShouldNotUpdateDishBecauseDishNotFound()
    {
        // Arrange
        var request = new UpdateDishDto(
            Id: Guid.NewGuid(),
            Title: _thirdTestDish.Title,
            Description: _thirdTestDish.Description,
            Price: _thirdTestDish.Price,
            WeightGrams: _thirdTestDish.WeightGrams,
            IsVegetarian: _thirdTestDish.IsVegetarian,
            Category: _thirdTestDish.Category,
            Attributes: DishAttributesDto.FromDomainModel(_thirdTestDish.Attributes),
            IngredientIds: [_firstIngredient.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(_dishesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteDishWithLinksAndAttachments()
    {
        // Arrange: додаємо зображення до _secondTestDish перед видаленням
        var image = DishImage.New(DishImageId.New(), "soup.png", _secondTestDish.Id);
        await Context.DishImages.AddAsync(image);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"{_dishesRoute}/{_secondTestDish.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbDish = await Context.Dishes.FirstOrDefaultAsync(x => x.Id == _secondTestDish.Id);
        var dbLinks = await Context.DishIngredients.Where(x => x.DishId == _secondTestDish.Id).ToListAsync();
        var dbImages = await Context.DishImages.Where(x => x.DishId == _secondTestDish.Id).ToListAsync();

        dbDish.Should().BeNull();
        dbLinks.Should().BeEmpty();
        dbImages.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotDeleteDishBecauseDishNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_dishesRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var existingDish = await Context.Dishes.FirstOrDefaultAsync(x => x.Id == _secondTestDish.Id);
        existingDish.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldUploadDishImage()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileBytes = "fake image binary content"u8.ToArray();
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
        content.Add(fileContent, "file", "borsch.jpg");

        // Act
        var response = await Client.PostAsync($"{_dishesRoute}/{_secondTestDish.Id}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<DishImageDto>();
        responseDto.Should().NotBeNull();
        responseDto!.OriginalName.Should().Be("borsch.jpg");

        var dbImage = await Context.DishImages
            .FirstOrDefaultAsync(x => x.Id == new DishImageId(responseDto.Id));

        dbImage.Should().NotBeNull();
        dbImage!.DishId.Should().Be(_secondTestDish.Id);
        dbImage.OriginalName.Should().Be("borsch.jpg");
    }

    [Fact]
    public async Task ShouldNotUploadDishImageBecauseDishNotFound()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent("fake image"u8.ToArray());
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/png");
        content.Add(fileContent, "file", "missing.png");

        // Act
        var response = await Client.PostAsync($"{_dishesRoute}/{Guid.NewGuid()}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Ingredients.AddRangeAsync(_firstIngredient, _secondIngredient);
        await Context.Dishes.AddAsync(_secondTestDish);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        NotificationService.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.DishImages.RemoveRange(Context.DishImages);
        Context.DishIngredients.RemoveRange(Context.DishIngredients);
        Context.Dishes.RemoveRange(Context.Dishes);
        await Context.SaveChangesAsync();

        Context.Ingredients.RemoveRange(Context.Ingredients);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }
}