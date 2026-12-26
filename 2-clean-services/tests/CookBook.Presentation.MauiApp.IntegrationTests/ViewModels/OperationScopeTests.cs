using CookBook.Domain.Recipes.Enums;
using CookBook.Presentation.MauiApp.IntegrationTests.MockedServices;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using CookBook.Presentation.MauiApplication.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Presentation.MauiApp.IntegrationTests.ViewModels;

/// <summary>
/// MAUI creates one scope for the whole window, so all view models in these tests come from one scope as well.
/// </summary>
public class OperationScopeTests : MauiTestsBase
{
    [Fact]
    public async Task Refused_Change_Is_Not_Saved_By_The_Next_Operation()
    {
        var original = Recipes.WithSingleIngredient;

        await ExecuteScopeAsync(async window =>
        {
            // The user edits a recipe and adds an ingredient, which another running application deletes meanwhile.
            var edit = window.GetRequiredService<RecipeEditViewModel>();
            edit.Id = original.Id;
            await edit.OnAppearingAsync();
            edit.Recipe.Name = "refused name";
            edit.SelectedNewIngredient = edit.Ingredients.Single(x => x.Id == Ingredients.Unused.Id);
            edit.IngredientAmountNew.Amount = 1;
            edit.IngredientAmountNew.Unit = MeasurementUnit.Pieces;
            await edit.AddNewIngredientToRecipeCommand.ExecuteAsync(null);
            await DeleteUnusedIngredientAsync();

            await edit.SaveRecipeCommand.ExecuteAsync(null);

            var alert = (TestAlertService)window.GetRequiredService<IAlertService>();
            Assert.True(alert.WasCalled);

            // Then the user creates an ingredient, which has nothing to do with the recipe.
            var create = window.GetRequiredService<IngredientCreateViewModel>();
            create.Ingredient.Name = "pepper";
            await create.SaveCommand.ExecuteAsync(null);
        });

        await ExecuteScopeAsync(async services =>
        {
            var dbContext = GetDbContext(services);
            var recipe = await dbContext.Recipes.SingleAsync(r => r.Id == original.Id);

            Assert.True(await dbContext.Ingredients.AnyAsync(i => i.Name == "pepper"));
            Assert.Equal(original.Name, recipe.Name);
        });
    }

    private async Task DeleteUnusedIngredientAsync()
        => await ExecuteScopeAsync(async anotherApplication =>
        {
            var dbContext = GetDbContext(anotherApplication);
            dbContext.Remove(await dbContext.Ingredients.SingleAsync(i => i.Id == Ingredients.Unused.Id));
            await dbContext.SaveChangesAsync();
        });
}
