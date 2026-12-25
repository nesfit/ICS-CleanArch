using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Models;
using CookBook.Common.Tests;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Shared.ValueObjects;
using NSubstitute;

namespace CookBook.Application.UnitTests.Ingredients;

public class UpdateIngredientTests
{
    private readonly IRepository<Ingredient> _ingredientRepositoryMock;
    private readonly IngredientService _service;

    public UpdateIngredientTests()
    {
        _ingredientRepositoryMock = Substitute.For<IRepository<Ingredient>>();
        _service = new IngredientService(_ingredientRepositoryMock, Substitute.For<IRecipeRepository>(), Substitute.For<ICookBookDbContext>());
    }

    [Fact]
    public async Task UpdateIngredient_WhenAllFieldsProvided_UpdatesAllProperties()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient();
        var request = new IngredientUpdateRequest(
            ingredient.Id,
            "updated name",
            "updated description",
            ImageUrl.CreateObject("https://updated.com/img.jpg").Value);

        _ingredientRepositoryMock.GetByIdAsync(ingredient.Id).Returns(ingredient);

        // Act
        var result = await _service.UpdateAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(ingredient.Id, result.Value);
        Assert.Equal(request.Name, ingredient.Name);
        Assert.Equal(request.Description, ingredient.Description);
        Assert.Equal(request.ImageUrl, ingredient.ImageUrl);
    }

    [Fact]
    public async Task UpdateIngredient_WhenOnlyNameChanged_UpdatesOnlyName()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient(
            imageUrl: ImageUrl.CreateObject("https://example.com/image.png").Value);
        var originalDescription = ingredient.Description;
        var originalImageUrl = ingredient.ImageUrl;
        var request = new IngredientUpdateRequest(
            ingredient.Id,
            "new name only",
            null,
            originalImageUrl);

        _ingredientRepositoryMock.GetByIdAsync(ingredient.Id).Returns(ingredient);

        // Act
        var result = await _service.UpdateAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(request.Name, ingredient.Name);
        Assert.Equal(originalDescription, ingredient.Description);
        Assert.Equal(originalImageUrl, ingredient.ImageUrl);
    }

    [Fact]
    public async Task UpdateIngredient_WhenOnlyCurrentImageProvided_DoesNotChangeAnything()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient(
            imageUrl: ImageUrl.CreateObject("https://example.com/image.png").Value);
        var originalName = ingredient.Name;
        var originalDescription = ingredient.Description;
        var originalImageUrl = ingredient.ImageUrl;
        var request = new IngredientUpdateRequest(
            ingredient.Id,
            null,
            null,
            originalImageUrl);

        _ingredientRepositoryMock.GetByIdAsync(ingredient.Id).Returns(ingredient);

        // Act
        var result = await _service.UpdateAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(originalName, ingredient.Name);
        Assert.Equal(originalDescription, ingredient.Description);
        Assert.Equal(originalImageUrl, ingredient.ImageUrl);
    }

    [Fact]
    public async Task UpdateIngredient_WithoutImageUrl_RemovesExistingImage()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient(
            description: "description",
            imageUrl: ImageUrl.CreateObject("https://example.com/image.png").Value);
        var originalName = ingredient.Name;
        var originalDescription = ingredient.Description;
        var request = new IngredientUpdateRequest(
            ingredient.Id,
            null,
            null,
            null);

        _ingredientRepositoryMock.GetByIdAsync(ingredient.Id).Returns(ingredient);

        // Act
        var result = await _service.UpdateAsync(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(originalName, ingredient.Name);
        Assert.Equal(originalDescription, ingredient.Description);
        Assert.Null(ingredient.ImageUrl);
    }

    [Fact]
    public async Task UpdateIngredient_WhenIngredientDoesNotExist_ReturnsNotFoundFailure()
    {
        // Arrange
        var ingredientId = Guid.NewGuid();
        var request = new IngredientUpdateRequest(
            ingredientId,
            "does not matter",
            null,
            null);

        _ingredientRepositoryMock.GetByIdAsync(ingredientId).Returns((Ingredient?)null);

        // Act
        var result = await _service.UpdateAsync(request);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(IngredientErrors.IngredientNotFoundError(ingredientId), result.Error);
    }

    [Fact]
    public async Task UpdateIngredient_WhenInvalidNameProvided_ReturnsFailure_AndDoesNotUpdateIngredient()
    {
        // Arrange
        var ingredient = IngredientTestData.CreateIngredient();
        var originalName = ingredient.Name;
        var originalDescription = ingredient.Description;
        var originalImageUrl = ingredient.ImageUrl;
        var request = new IngredientUpdateRequest(
            ingredient.Id,
            string.Empty,
            "new description",
            null);

        _ingredientRepositoryMock.GetByIdAsync(ingredient.Id).Returns(ingredient);

        // Act
        var result = await _service.UpdateAsync(request);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(IngredientErrors.IngredientNameEmptyError(), result.Error);
        Assert.Equal(originalName, ingredient.Name);
        Assert.Equal(originalDescription, ingredient.Description);
        Assert.Equal(originalImageUrl, ingredient.ImageUrl);
    }
}
