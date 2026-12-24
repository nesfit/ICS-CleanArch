using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Ingredients;
using CookBook.Common.Tests;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.Errors;
using NSubstitute;

namespace CookBook.Application.UnitTests.Ingredients;

public class DeleteIngredientTests
{
    private readonly IRepository<Ingredient> _ingredientRepositoryMock;
    private readonly IRecipeRepository _recipeRepositoryMock;
    private readonly IngredientService _service;

    public DeleteIngredientTests()
    {
        _ingredientRepositoryMock = Substitute.For<IRepository<Ingredient>>();
        _recipeRepositoryMock = Substitute.For<IRecipeRepository>();
        _service = new IngredientService(_ingredientRepositoryMock, _recipeRepositoryMock, Substitute.For<ICookBookDbContext>());
    }

    [Fact]
    public async Task DeleteIngredient_WhenIngredientExists_RemovesIngredient()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient();
        var ingredientId = ingredient.Id;

        _ingredientRepositoryMock.GetByIdAsync(ingredientId).Returns(ingredient);
        _recipeRepositoryMock.GetRecipeCountByIngredientIdAsync(ingredientId).Returns(0);

        // Act
        var result = await _service.DeleteAsync(ingredientId);

        // Assert
        Assert.True(result.IsSuccess);
        _ingredientRepositoryMock.Received(1).Delete(ingredient);
    }

    [Fact]
    public async Task DeleteIngredient_WhenIngredientDoesNotExist_ReturnsNotFoundFailure()
    {
        // Arrange
        var ingredientId = Guid.NewGuid();

        _ingredientRepositoryMock.GetByIdAsync(ingredientId).Returns((Ingredient?)null);

        // Act
        var result = await _service.DeleteAsync(ingredientId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(IngredientErrors.IngredientNotFoundError(ingredientId), result.Error);

        _recipeRepositoryMock.DidNotReceive().GetRecipeCountByIngredientIdAsync(Arg.Any<Guid>());
        _ingredientRepositoryMock.DidNotReceive().Delete(Arg.Any<Ingredient>());
    }

    [Fact]
    public async Task DeleteIngredient_WhenIngredientIsUsed_ReturnsValidationFailure()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient();
        var ingredientId = ingredient.Id;

        _ingredientRepositoryMock.GetByIdAsync(ingredientId).Returns(ingredient);
        _recipeRepositoryMock.GetRecipeCountByIngredientIdAsync(ingredientId).Returns(1);

        // Act
        var result = await _service.DeleteAsync(ingredientId);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(IngredientErrors.IngredientIsUsedAndCanNotBeDeletedError(1), result.Error);
        
        _ingredientRepositoryMock.DidNotReceive().Delete(Arg.Any<Ingredient>());
    }
}
