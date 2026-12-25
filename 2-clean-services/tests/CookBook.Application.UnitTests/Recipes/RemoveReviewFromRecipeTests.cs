using CookBook.Application.ExternalInterfaces;
using CookBook.Common.Tests;
using CookBook.Application.Recipes;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Recipes;

public class RemoveReviewFromRecipeTests
{
    private readonly IRecipeRepository _recipeRepositoryMock;
    private readonly RecipeService _service;

    public RemoveReviewFromRecipeTests()
    {
        _recipeRepositoryMock = Substitute.For<IRecipeRepository>();
        _service = new RecipeService(_recipeRepositoryMock, Substitute.For<IRepository<Ingredient>>(), Substitute.For<ICookBookDbContext>());
    }

    [Fact]
    public async Task RemoveReviewFromRecipe_WithExistingReview_RemovesReview()
    {
        // Arrange
        var recipe = RecipeTestData.CreateRecipe();
        var reviewId = recipe.AddReview(4, "Good.").Value;

        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.RemoveReviewAsync(recipe.Id, reviewId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(recipe.Reviews);
    }

    [Fact]
    public async Task RemoveReviewFromRecipe_WithNonExistingRecipe_ReturnsFailure()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var reviewId = Guid.NewGuid();

        _recipeRepositoryMock.GetByIdAsync(recipeId).Returns((Recipe?)null);

        // Act
        var result = await _service.RemoveReviewAsync(recipeId, reviewId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeErrors.RecipeNotFoundError(recipeId), result.Error);
    }

    [Fact]
    public async Task RemoveReviewFromRecipe_WithNonExistingReview_ReturnsFailure()
    {
        // Arrange
        var recipe = RecipeTestData.CreateRecipe();
        var reviewId = Guid.NewGuid();

        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.RemoveReviewAsync(recipe.Id, reviewId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeReviewErrors.RecipeReviewNotFoundError(reviewId, recipe.Id), result.Error);
        Assert.Empty(recipe.Reviews);
    }
}
