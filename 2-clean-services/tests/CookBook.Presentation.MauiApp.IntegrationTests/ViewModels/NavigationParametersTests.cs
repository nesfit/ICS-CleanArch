using CookBook.Presentation.MauiApp.IntegrationTests.MockedServices;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using CookBook.Presentation.MauiApplication.ViewModels;

namespace CookBook.Presentation.MauiApp.IntegrationTests.ViewModels;

// One screen sends the parameters, the other one receives them. Both must agree on the name and the type.
public class NavigationParametersTests : MauiTestsBase
{
    [Fact]
    public async Task IngredientDetail_Should_Receive_Id_From_List()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var list = sp.GetRequiredService<IngredientListViewModel>();
            await list.GoToDetailCommand.ExecuteAsync(Ingredients.Lemon.Id);

            var detail = sp.GetRequiredService<IngredientDetailViewModel>();
            detail.ApplyQueryAttributes(GetSentParameters(sp));

            Assert.Equal(Ingredients.Lemon.Id, detail.Id);
        });
    }

    [Fact]
    public async Task IngredientEdit_Should_Receive_Id_From_Detail()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var detail = sp.GetRequiredService<IngredientDetailViewModel>();
            detail.Id = Ingredients.Lemon.Id;
            await detail.GoToEditCommand.ExecuteAsync(null);

            var edit = sp.GetRequiredService<IngredientEditViewModel>();
            edit.ApplyQueryAttributes(GetSentParameters(sp));

            Assert.Equal(Ingredients.Lemon.Id, edit.Id);
        });
    }

    [Fact]
    public async Task RecipeDetail_Should_Receive_Id_From_List_And_From_Ingredient()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var recipeId = Recipes.WithSingleIngredient.Id;

            var list = sp.GetRequiredService<RecipeListViewModel>();
            await list.GoToDetailCommand.ExecuteAsync(recipeId);
            var fromList = sp.GetRequiredService<RecipeDetailViewModel>();
            fromList.ApplyQueryAttributes(GetSentParameters(sp));

            var ingredient = sp.GetRequiredService<IngredientDetailViewModel>();
            await ingredient.GoToRecipeDetailCommand.ExecuteAsync(recipeId);
            var fromIngredient = sp.GetRequiredService<RecipeDetailViewModel>();
            fromIngredient.ApplyQueryAttributes(GetSentParameters(sp));

            Assert.Equal(recipeId, fromList.Id);
            Assert.Equal(recipeId, fromIngredient.Id);
        });
    }

    [Fact]
    public async Task RecipeEdit_Should_Receive_Id_From_Detail()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var detail = sp.GetRequiredService<RecipeDetailViewModel>();
            detail.Id = Recipes.WithSingleIngredient.Id;
            await detail.OnAppearingAsync();
            await detail.GoToEditCommand.ExecuteAsync(null);

            var edit = sp.GetRequiredService<RecipeEditViewModel>();
            edit.ApplyQueryAttributes(GetSentParameters(sp));

            Assert.Equal(Recipes.WithSingleIngredient.Id, edit.Id);
        });
    }

    [Fact]
    public async Task Missing_Id_Should_Keep_The_Current_One()
    {
        await ExecuteScopeAsync(sp =>
        {
            var detail = sp.GetRequiredService<IngredientDetailViewModel>();
            detail.Id = Ingredients.Lemon.Id;

            detail.ApplyQueryAttributes(new Dictionary<string, object>());

            Assert.Equal(Ingredients.Lemon.Id, detail.Id);
            return Task.CompletedTask;
        });
    }

    private static IDictionary<string, object> GetSentParameters(IServiceProvider sp)
    {
        var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
        return navigation.Parameters!.ToDictionary(x => x.Key, x => x.Value!);
    }
}
