using CookBook.Application.IntegrationTests.Infrastructure;
using CookBook.Application.Recipes;

namespace CookBook.Application.IntegrationTests.Recipes;

public class GetRecipeListByContainingIngredientIdTests : BaseIntegrationTest
{
    [Fact]
    public async Task Get_Recipe_List_By_Containing_IngredientId_With_Lemon_Returns_Recipes_Containing_Lemon()
    {
        // Arrange
        var lemon = Ingredients.Lemon;
        var expectedRecipeIds = new[]
        {
            Recipes.WithTwoIngredients.Id,
            Recipes.WithDuplicateIngredientEntries.Id
        };


        // Act
        var result = await RecipeService.GetListByIngredientIdAsync(lemon.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedRecipeIds.Length, result.Value.Count);
        foreach (var expectedRecipeId in expectedRecipeIds)
        {
            Assert.Contains(result.Value, recipe => recipe.Id == expectedRecipeId);
        }
    }

    [Fact]
    public async Task Get_Recipe_List_By_Containing_IngredientId_With_Ingredient_Used_In_No_Recipes_Returns_Empty_List()
    {
        // Arrange
        var ingredient = Ingredients.Unused;

        // Act
        var result = await RecipeService.GetListByIngredientIdAsync(ingredient.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }
}
