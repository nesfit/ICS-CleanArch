using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes;
using CookBook.Application.Recipes.Models;
using CookBook.Common.Tests;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Recipes;

public class CreateRecipeTests
{
    private readonly IRecipeRepository _recipeRepositoryMock;
    private readonly IIngredientRepository _ingredientRepositoryMock;
    private readonly RecipeService _service;

    public CreateRecipeTests()
    {
        _recipeRepositoryMock = Substitute.For<IRecipeRepository>();

        _ingredientRepositoryMock = Substitute.For<IIngredientRepository>();
        // Every ingredient exists, unless a test says otherwise.
        _ingredientRepositoryMock.GetMissingIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>()).Returns([]);
        _service = new RecipeService(_recipeRepositoryMock, _ingredientRepositoryMock, Substitute.For<ICookBookDbContext>());
    }

    [Fact]
    public async Task CreateRecipe_WithAllProperties_AddsRecipeToRepository()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient();
        var recipeIngredientRequest = new RecipeCreateIngredientRequest(
            ingredient.Id,
            IngredientAmount.CreateObject(200).Value,
            MeasurementUnit.Pieces);
        var request = new RecipeCreateRequest(
            Name: RecipeName.CreateObject("new recipe").Value,
            Description: "description",
            ImageUrl: ImageUrl.CreateObject("https://example.com/image.jpg").Value,
            Duration: RecipeDuration.CreateObject(TimeSpan.FromMinutes(30)).Value,
            Type: RecipeType.MainDish,
            Ingredients:
            [
                recipeIngredientRequest
            ]);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);

        var addedRecipe = Arg.Is<Recipe>(recipe =>
            recipe.Id == result.Value &&
            recipe.Name == request.Name &&
            recipe.Description == request.Description &&
            recipe.ImageUrl == request.ImageUrl &&
            recipe.Duration == request.Duration &&
            recipe.Type == request.Type &&
            recipe.Ingredients.Count == 1 &&
            recipe.Ingredients.Single().IngredientId == ingredient.Id &&
            recipe.Ingredients.Single().Amount == recipeIngredientRequest.Amount &&
            recipe.Ingredients.Single().Unit == recipeIngredientRequest.Unit);
        _recipeRepositoryMock.Received(1).Add(addedRecipe);
    }

    [Fact]
    public async Task CreateRecipe_WithEmptyIngredients_ReturnsFailure()
    {
        // Arrange
        var request = new RecipeCreateRequest(
            Name: RecipeName.CreateObject("new recipe").Value,
            Description: "description",
            ImageUrl: ImageUrl.CreateObject("https://example.com/image.jpg").Value,
            Duration: RecipeDuration.CreateObject(TimeSpan.FromMinutes(30)).Value,
            Type: RecipeType.MainDish,
            Ingredients: []);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeErrors.RecipeMinimumNumberOfIngredientsError(), result.Error);
        _recipeRepositoryMock.DidNotReceive().Add(Arg.Any<Recipe>());
    }

    [Fact]
    public async Task CreateRecipe_WithNullIngredients_ReturnsFailure()
    {
        // Arrange
        var request = new RecipeCreateRequest(
            Name: RecipeName.CreateObject("new recipe").Value,
            Description: "description",
            ImageUrl: ImageUrl.CreateObject("https://example.com/image.jpg").Value,
            Duration: RecipeDuration.CreateObject(TimeSpan.FromMinutes(30)).Value,
            Type: RecipeType.MainDish,
            Ingredients: null);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeErrors.RecipeMinimumNumberOfIngredientsError(), result.Error);
        _recipeRepositoryMock.DidNotReceive().Add(Arg.Any<Recipe>());
    }

    [Fact]
    public async Task CreateRecipe_WithNonExistingIngredient_ReturnsFailure()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        var request = new RecipeCreateRequest(
            Name: RecipeName.CreateObject("new recipe").Value,
            Description: "description",
            ImageUrl: ImageUrl.CreateObject("https://example.com/image.jpg").Value,
            Duration: RecipeDuration.CreateObject(TimeSpan.FromMinutes(30)).Value,
            Type: RecipeType.MainDish,
            Ingredients:
            [
                new RecipeCreateIngredientRequest(
                    missingId,
                    IngredientAmount.CreateObject(200).Value,
                    MeasurementUnit.Pieces)
            ]);

        _ingredientRepositoryMock.GetMissingIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>()).Returns([missingId]);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(IngredientErrors.IngredientNotFoundError(missingId), result.Error);
        _recipeRepositoryMock.DidNotReceive().Add(Arg.Any<Recipe>());
    }

    [Fact]
    public async Task CreateRecipe_WithMoreThanMaximumIngredients_ReturnsFailure()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient();
        var ingredients = Enumerable.Range(0, Recipe.MaxIngredients + 1)
            .Select(_ => new RecipeCreateIngredientRequest(
                ingredient.Id,
                IngredientAmount.CreateObject(200).Value,
                MeasurementUnit.Pieces))
            .ToList();
        var request = new RecipeCreateRequest(
            Name: RecipeName.CreateObject("new recipe").Value,
            Description: "description",
            ImageUrl: ImageUrl.CreateObject("https://example.com/image.jpg").Value,
            Duration: RecipeDuration.CreateObject(TimeSpan.FromMinutes(30)).Value,
            Type: RecipeType.MainDish,
            Ingredients: ingredients);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeErrors.RecipeMaximumNumberOfIngredientsError(Guid.Empty).Code, result.Error.Code);
        _recipeRepositoryMock.DidNotReceive().Add(Arg.Any<Recipe>());
    }
}
