using CookBook.Application.IntegrationTests.Infrastructure;
using CookBook.Application.Recipes.Models;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.IntegrationTests.Recipes;

public class ChangeRecipeTests : BaseIntegrationTest
{
    [Fact]
    public async Task Create_SavesRecipeWithIngredients()
    {
        var ingredient = Ingredients.All.First();
        var request = new RecipeCreateRequest(
            RecipeName.CreateObject("New recipe").Value,
            "description",
            null,
            RecipeDuration.CreateObject(TimeSpan.FromMinutes(10)).Value,
            RecipeType.Soup,
            [new RecipeCreateIngredientRequest(ingredient.Id, IngredientAmount.CreateObject(2).Value, MeasurementUnit.Pieces)]);

        var result = await RecipeService.CreateAsync(request);

        Assert.True(result.IsSuccess);
        var recipe = await LoadRecipeAsync(result.Value);
        Assert.Equal(ingredient.Id, Assert.Single(recipe.Ingredients).IngredientId);
    }

    [Fact]
    public async Task AddReview_ToExistingRecipe_SavesReview()
    {
        var recipeId = Recipes.All.First().Id;
        var originalCount = (await LoadRecipeAsync(recipeId)).Reviews.Count;

        var result = await RecipeService.AddReviewAsync(recipeId, new AddRecipeReviewRequest(5, "Great"));

        Assert.True(result.IsSuccess);
        var recipe = await LoadRecipeAsync(recipeId);
        Assert.Equal(originalCount + 1, recipe.Reviews.Count);
        Assert.Contains(recipe.Reviews, review => review.Id == result.Value);
    }

    [Fact]
    public async Task Update_ReplacesIngredients()
    {
        var recipeId = Recipes.All.First().Id;
        var ingredient = Ingredients.All.Last();
        var request = new RecipeUpdateWithIngredientsRequest(recipeId, null, null, null, null, null,
            [new RecipeUpdateIngredientRequest(ingredient.Id, IngredientAmount.CreateObject(3).Value, MeasurementUnit.Pieces)]);

        var result = await RecipeService.UpdateAsync(request);

        Assert.True(result.IsSuccess);
        var recipe = await LoadRecipeAsync(recipeId);
        Assert.Equal(ingredient.Id, Assert.Single(recipe.Ingredients).IngredientId);
    }

    [Fact]
    public async Task Delete_RemovesRecipe()
    {
        var recipeId = Recipes.All.First().Id;

        var result = await RecipeService.DeleteAsync(recipeId);

        Assert.True(result.IsSuccess);
        Assert.False(await DbContext.Recipes.AnyAsync(recipe => recipe.Id == recipeId));
    }

    private async Task<Recipe> LoadRecipeAsync(Guid id)
    {
        DbContext.ChangeTracker.Clear();
        return await DbContext.Recipes
            .Include(recipe => recipe.Ingredients)
            .Include(recipe => recipe.Reviews)
            .SingleAsync(recipe => recipe.Id == id);
    }
}
