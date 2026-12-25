using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes;
using CookBook.Common.Tests;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Recipes;

public class DeleteRecipeTests
{
    private readonly IRecipeRepository _recipeRepositoryMock;
    private readonly RecipeService _service;

    public DeleteRecipeTests()
    {
        _recipeRepositoryMock = Substitute.For<IRecipeRepository>();
        _service = new RecipeService(_recipeRepositoryMock, Substitute.For<IRepository<Ingredient>>(), Substitute.For<ICookBookDbContext>());
    }

    [Fact]
    public async Task DeleteRecipe_WithExistingRecipe_DeletesRecipe()
    {
        // Arrange
        var recipe = RecipeTestData.CreateRecipe();

        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.DeleteAsync(recipe.Id);

        // Assert
        Assert.True(result.IsSuccess);
        _recipeRepositoryMock.Received(1).Delete(recipe);
    }

    [Fact]
    public async Task DeleteRecipe_WithNonExistingRecipe_ReturnsFailure()
    {
        // Arrange
        var recipeId = Guid.NewGuid();

        _recipeRepositoryMock.GetByIdAsync(recipeId).Returns((Recipe?)null);

        // Act
        var result = await _service.DeleteAsync(recipeId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(RecipeErrors.RecipeNotFoundError(recipeId), result.Error);
        _recipeRepositoryMock.DidNotReceive().Delete(Arg.Any<Recipe>());
    }
}
