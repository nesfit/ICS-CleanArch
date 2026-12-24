using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes;
using CookBook.Application.Recipes.Models;
using CookBook.Common.Tests;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Recipes;

public class AddReviewToRecipeTests
{
    private readonly IRecipeRepository _recipeRepositoryMock;
    private readonly RecipeService _service;

    public AddReviewToRecipeTests()
    {
        _recipeRepositoryMock = Substitute.For<IRecipeRepository>();
        _service = new RecipeService(_recipeRepositoryMock, Substitute.For<IRepository<Ingredient>>(), Substitute.For<ICookBookDbContext>());
    }

    [Fact]
    public async Task AddReviewToRecipe_WithValidData_AddsReview()
    {
        // Arrange
        var recipe = RecipeTestData.CreateRecipe();
        var request = new AddRecipeReviewRequest(5, "Excellent coffee.");

        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.AddReviewAsync(recipe.Id, request);

        // Assert
        Assert.True(result.IsSuccess);

        var review = Assert.Single(recipe.Reviews);
        Assert.Equal(result.Value, review.Id);
        Assert.Equal(request.Rating, review.Mark);
        Assert.Equal(request.Comment, review.Description);
    }

    [Fact]
    public async Task AddReviewToRecipe_WithNonExistingRecipe_ReturnsFailure()
    {
        // Arrange
        var recipeId = Guid.NewGuid();

        _recipeRepositoryMock.GetByIdAsync(recipeId).Returns((Recipe?)null);

        // Act
        var result = await _service.AddReviewAsync(
            recipeId,
            new AddRecipeReviewRequest(5, "Excellent coffee."));

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeErrors.RecipeNotFoundError(recipeId), result.Error);
    }

    [Fact]
    public async Task AddReviewToRecipe_WithInvalidMark_ReturnsFailure()
    {
        // Arrange
        var recipe = RecipeTestData.CreateRecipe();
        var invalidMark = 6;

        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.AddReviewAsync(
            recipe.Id,
            new AddRecipeReviewRequest(invalidMark, "Excellent coffee."));

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeReviewErrors.RecipeReviewMarkOutOfRangeError(invalidMark), result.Error);
        Assert.Empty(recipe.Reviews);
    }
}
