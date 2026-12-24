using CookBook.Application.IntegrationTests.Infrastructure;
using CookBook.Application.Recipes.Queries;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.IntegrationTests.Recipes.Queries;

public class GetRecipeDetailQueryTests : BaseIntegrationTest
{
    [Fact]
    public async Task Get_Recipe_Detail_Query_Returns_Result_When_Recipe_Exists()
    {
        // Arrange
        var recipe = Recipes.WithTwoIngredients;
        var query = new GetRecipeDetailQuery(recipe.Id);

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        
        Assert.Equal(recipe.Id, result.Value.Id);
        Assert.Equal(recipe.Name, result.Value.Name);
        Assert.Equal(recipe.Description, result.Value.Description);
        Assert.Equal(recipe.ImageUrl, result.Value.ImageUrl);
        Assert.Equal(recipe.Duration, result.Value.Duration);
        Assert.Equal(recipe.Type, result.Value.Type);
        Assert.Equal(recipe.Ingredients.Count, result.Value.Ingredients.Count);
        Assert.Empty(result.Value.Reviews);
        Assert.Null(result.Value.AverageMark);
    }

    [Fact]
    public async Task Get_Recipe_Detail_Query_Returns_Result_With_All_Ingredients_When_Recipe_Exists()
    {
        // Arrange
        var recipe = Recipes.WithTwoIngredients;
        var query = new GetRecipeDetailQuery(recipe.Id);

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        
        Assert.Equal(recipe.Ingredients.Count, result.Value.Ingredients.Count);

        var actualIngredientsById = result.Value.Ingredients.ToDictionary(x => x.Id);
        foreach (var expectedIngredientAmount in recipe.Ingredients)
        {
            Assert.True(actualIngredientsById.TryGetValue(expectedIngredientAmount.Id, out var actualIngredientAmount));
            Assert.NotNull(actualIngredientAmount);

            Assert.Equal(expectedIngredientAmount.Id, actualIngredientAmount.Id);
            Assert.Equal(expectedIngredientAmount.Amount, actualIngredientAmount.Amount);
            Assert.Equal(expectedIngredientAmount.Unit, actualIngredientAmount.Unit);
            Assert.Equal(expectedIngredientAmount.IngredientId, actualIngredientAmount.IngredientId);
            var expectedIngredient = Ingredients.All.Single(i => i.Id == expectedIngredientAmount.IngredientId);
            Assert.Equal(expectedIngredient.Name, actualIngredientAmount.IngredientName);
        }
    }

    [Fact]
    public async Task Get_Recipe_Detail_Query_Returns_Result_With_All_Reviews_When_Recipe_Exists()
    {
        // Arrange
        var recipe = Recipes.WithSingleIngredient;
        var expectedReviews = recipe.Reviews.ToDictionary(review => review.Id);
        var query = new GetRecipeDetailQuery(recipe.Id);

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedReviews.Count, result.Value.Reviews.Count);
        Assert.Equal(recipe.AverageMark, result.Value.AverageMark);

        var reviewsById = result.Value.Reviews.ToDictionary(x => x.Id);
        foreach (var expectedReview in expectedReviews.Values)
        {
            Assert.Equal(expectedReview.Mark, reviewsById[expectedReview.Id].Mark);
            Assert.Equal(expectedReview.Description, reviewsById[expectedReview.Id].Description);
        }
    }

    [Fact]
    public async Task Get_Recipe_Detail_Query_Returns_Failure_When_Recipe_Does_Not_Exist()
    {
        // Arrange
        var id = new RecipeId(Guid.NewGuid());
        var query = new GetRecipeDetailQuery(id);

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains($"Recipe {id.Value} not found", result.Error.Message);
    }
}
