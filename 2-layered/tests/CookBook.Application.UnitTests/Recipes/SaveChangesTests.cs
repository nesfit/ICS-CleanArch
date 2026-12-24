using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes;
using CookBook.Application.Recipes.Models;
using CookBook.Common.Tests;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Recipes;

public class SaveChangesTests
{
    private readonly IRecipeRepository _recipeRepositoryMock = Substitute.For<IRecipeRepository>();
    private readonly ICookBookDbContext _dbContextMock = Substitute.For<ICookBookDbContext>();
    private readonly RecipeService _service;

    public SaveChangesTests()
    {
        _service = new RecipeService(_recipeRepositoryMock, Substitute.For<IRepository<Ingredient>>(), _dbContextMock);
    }

    [Fact]
    public async Task SuccessfulChange_IsSavedOnce()
    {
        // Arrange
        var recipe = RecipeTestData.CreateRecipe();
        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);

        // Act
        var result = await _service.AddReviewAsync(recipe.Id, new AddRecipeReviewRequest(5, "Great"));

        // Assert
        Assert.True(result.IsSuccess);
        await _dbContextMock.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FailedChange_IsNotSaved()
    {
        // Arrange
        var recipe = RecipeTestData.CreateRecipe();
        _recipeRepositoryMock.GetByIdAsync(recipe.Id).Returns(recipe);
        var request = new RecipeUpdateWithIngredientsRequest(
            recipe.Id, RecipeName.CreateObject("new name").Value, null, null, null, null, []);

        // Act
        var result = await _service.UpdateAsync(request);

        // Assert
        Assert.True(result.IsFailure);
        await _dbContextMock.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
