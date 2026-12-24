using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Models;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Shared.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Ingredients;

public class CreateIngredientTests
{
    private readonly IRepository<Ingredient> _ingredientRepositoryMock;
    private readonly IngredientService _service;

    public CreateIngredientTests()
    {
        _ingredientRepositoryMock = Substitute.For<IRepository<Ingredient>>();
        
        _service = new IngredientService(_ingredientRepositoryMock, Substitute.For<IRecipeRepository>(), Substitute.For<ICookBookDbContext>());
    }

    [Fact]
    public async Task CreateIngredient_WithAllProperties_AddsIngredientToRepository()
    {
        // Arrange
        var request = new IngredientCreateRequest(
            Name: "new ingredient",
            Description: "new ingredient description",
            ImageUrl: ImageUrl.CreateObject("https://example.com/image.jpg").Value);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);
        
        var addedIngredient = Arg.Is<Ingredient>(ingredient =>
            ingredient.Id == result.Value &&
            ingredient.Name == request.Name &&
            ingredient.Description == request.Description &&
            ingredient.ImageUrl == request.ImageUrl);
        
        _ingredientRepositoryMock.Received(1).Add(addedIngredient);
    }

    [Fact]
    public async Task CreateIngredient_WithNullableOptionalFields_AddsIngredientToRepository()
    {
        // Arrange
        var request = new IngredientCreateRequest(
            Name: "new ingredient",
            Description: null,
            ImageUrl: null);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);

        var addedIngredient = Arg.Is<Ingredient>(ingredient =>
            ingredient.Id == result.Value &&
            ingredient.Name == request.Name &&
            ingredient.Description == request.Description &&
            ingredient.ImageUrl == request.ImageUrl);
        
        _ingredientRepositoryMock.Received(1).Add(addedIngredient);
    }
    
    [Fact]
    public async Task CreateIngredient_WithEmptyName_Returns_Failure()
    {
        // Arrange
        var request = new IngredientCreateRequest(
            Name: string.Empty,
            Description: null,
            ImageUrl: null);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsFailure);
        
        _ingredientRepositoryMock.DidNotReceive().Add(Arg.Any<Ingredient>());
    }
}
