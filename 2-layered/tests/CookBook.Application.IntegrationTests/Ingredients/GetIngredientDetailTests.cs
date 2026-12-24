using CookBook.Application.Ingredients;
using CookBook.Application.IntegrationTests.Infrastructure;

namespace CookBook.Application.IntegrationTests.Ingredients;

public class GetIngredientDetailTests : BaseIntegrationTest
{
    [Fact]
    public async Task Get_Ingredient_Detail_Returns_Result_When_Ingredient_Exists()
    {
        // Arrange
        var ingredient = Ingredients.Water;
        
        // Act
        var result = await IngredientService.GetDetailAsync(ingredient.Id);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        
        // Assert
        Assert.Equal(ingredient.Id, result.Value.Id);
        Assert.Equal(ingredient.Name, result.Value.Name);
        Assert.Equal(ingredient.Description, result.Value.Description);
        Assert.Equal(ingredient.ImageUrl, result.Value.ImageUrl);
    }

    [Fact]
    public async Task Get_Ingredient_Detail_Returns_Failure_When_Ingredient_Does_Not_Exist()
    {
        // Arrange
        var id = Guid.NewGuid();
        
        // Act
        var result = await IngredientService.GetDetailAsync(id);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains($"Ingredient {id} not found", result.Error.Message);
    }
}
