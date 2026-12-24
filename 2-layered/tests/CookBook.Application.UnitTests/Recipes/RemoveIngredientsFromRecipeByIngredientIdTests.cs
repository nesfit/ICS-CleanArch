using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes;
using CookBook.Common.Tests;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Recipes;

public class RemoveIngredientsFromRecipeByIngredientIdTests
{
    private readonly IRecipeRepository _recipeRepositoryMock;
    private readonly RecipeService _service;

    public RemoveIngredientsFromRecipeByIngredientIdTests()
    {
        _recipeRepositoryMock = Substitute.For<IRecipeRepository>();
        _service = new RecipeService(_recipeRepositoryMock, Substitute.For<IRepository<Ingredient>>(), Substitute.For<ICookBookDbContext>());
    }

    [Fact]
    public async Task RemoveIngredientsFromRecipeByIngredientId_WithSingleMatchingIngredient_RemovesIngredient()
    {
        // Arrange
        var ingredientToRemove = IngredientTestData.CreateIngredient();
        var ingredientToKeep = IngredientTestData.CreateIngredient();
        var recipe = RecipeTestData.CreateRecipe(
        ingredients: [
            new RecipeIngredientData(
                ingredientToRemove.Id,
                IngredientAmount.CreateObject(1).Value,
                MeasurementUnit.Pieces),
            new RecipeIngredientData(
                ingredientToKeep.Id,
                IngredientAmount.CreateObject(1).Value,
                MeasurementUnit.Pieces)
        ]);

        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.RemoveIngredientsAsync(recipe.Id, ingredientToRemove.Id);

        // Assert
        Assert.True(result.IsSuccess);
        var remainingIngredient = Assert.Single(recipe.Ingredients);
        Assert.Equal(ingredientToKeep.Id, remainingIngredient.IngredientId);
    }

    [Fact]
    public async Task RemoveIngredientsFromRecipeByIngredientId_WithMultipleMatchingIngredients_RemovesAllMatchingIngredients()
    {
        // Arrange
        var ingredientToRemove = IngredientTestData.CreateIngredient();
        var ingredientToKeep = IngredientTestData.CreateIngredient();
        var recipe = RecipeTestData.CreateRecipe(
        ingredients: [
            new RecipeIngredientData(
                ingredientToRemove.Id,
                IngredientAmount.CreateObject(1).Value,
                MeasurementUnit.Pieces),
            new RecipeIngredientData(
                ingredientToRemove.Id,
                IngredientAmount.CreateObject(2).Value,
                MeasurementUnit.Pieces),
            new RecipeIngredientData(
                ingredientToKeep.Id,
                IngredientAmount.CreateObject(1).Value,
                MeasurementUnit.Pieces)
        ]);

        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.RemoveIngredientsAsync(recipe.Id, ingredientToRemove.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(recipe.Ingredients, ingredient => ingredient.IngredientId == ingredientToRemove.Id);
        Assert.Contains(recipe.Ingredients, ingredient => ingredient.IngredientId == ingredientToKeep.Id);
    }

    [Fact]
    public async Task RemoveIngredientsFromRecipeByIngredientId_WithNonExistingRecipe_ReturnsFailure()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var ingredientId = IngredientTestData.CreateIngredient().Id;

        _recipeRepositoryMock.GetByIdAsync(recipeId).Returns((Recipe?)null);

        // Act
        var result = await _service.RemoveIngredientsAsync(recipeId, ingredientId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeErrors.RecipeNotFoundError(recipeId), result.Error);
    }

    [Fact]
    public async Task RemoveIngredientsFromRecipeByIngredientId_WithLastIngredient_ReturnsFailure()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient();
        var recipe = RecipeTestData.CreateRecipe(
        ingredients: [
            new RecipeIngredientData(
                ingredient.Id,
                IngredientAmount.CreateObject(1).Value,
                MeasurementUnit.Pieces)
        ]);
        var originalIngredient = Assert.Single(recipe.Ingredients);

        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.RemoveIngredientsAsync(recipe.Id, ingredient.Id);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeErrors.RecipeMinimumNumberOfIngredientsError(recipe.Id), result.Error);
        Assert.Same(originalIngredient, Assert.Single(recipe.Ingredients));
    }
}
