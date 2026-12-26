using CookBook.Common.Tests;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Recipes.Enums;
using CookBook.Presentation.MauiApp.IntegrationTests.MockedServices;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using CookBook.Presentation.MauiApplication.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Presentation.MauiApp.IntegrationTests.ViewModels.Recipes;

public class RecipeCreateViewModelTests : MauiTestsBase
{
    [Fact]
    public async Task LoadDataAsync_Should_Load_Ingredients()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeCreateViewModel>();

            await vm.OnAppearingAsync();

            Assert.NotEmpty(vm.Ingredients);
        });
    }

    [Fact]
    public async Task AddNewIngredientCommand_Should_Add_Selected_Ingredient_And_Reset_Selection()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeCreateViewModel>();

            await vm.OnAppearingAsync();

            vm.SelectedNewIngredient = vm.Ingredients.Single(x => x.Id.Value == Ingredients.Lemon.Id.Value);
            vm.IngredientAmountNew.Amount = 120;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;

            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            Assert.Single(vm.Recipe.Ingredients);
            var added = vm.Recipe.Ingredients.Single();
            Assert.Equal(Ingredients.Lemon.Id.Value, added.IngredientId);
            Assert.Equal(Ingredients.Lemon.Name, added.IngredientName);
            Assert.Equal(120, added.Amount);
            Assert.Equal(MeasurementUnit.Pieces, added.Unit);
            Assert.Equal(Guid.Empty, vm.IngredientAmountNew.IngredientId);
            Assert.Equal(0, vm.IngredientAmountNew.Amount);
            Assert.Equal(MeasurementUnit.None, vm.IngredientAmountNew.Unit);
            Assert.Null(vm.SelectedNewIngredient);
        });
    }

    [Fact]
    public async Task AddNewIngredientCommand_Should_Not_Add_When_Ingredient_Is_Not_Selected()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var vm = sp.GetRequiredService<RecipeCreateViewModel>();

            await vm.OnAppearingAsync();

            vm.IngredientAmountNew.Amount = 120;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;

            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            Assert.Empty(vm.Recipe.Ingredients);
            Assert.Empty(messenger.SentMessages);
        });
    }

    [Fact]
    public async Task RemoveIngredientCommand_Should_Remove_Ingredient_And_Send_Delete_Message()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var vm = sp.GetRequiredService<RecipeCreateViewModel>();

            await vm.OnAppearingAsync();

            var model = new RecipeIngredientListModel
            {
                RecipeIngredientId = Guid.Empty,
                IngredientId = Ingredients.Water.Id.Value,
                IngredientName = Ingredients.Water.Name,
                IngredientImageUrl = Ingredients.Water.ImageUrl?.Value,
                Amount = 50,
                Unit = MeasurementUnit.Ml
            };

            vm.Recipe.Ingredients.Add(model);

            vm.RemoveIngredientCommand.Execute(model);

            Assert.Empty(vm.Recipe.Ingredients);
            Assert.Contains(messenger.SentMessages, message => message is RecipeIngredientDeleteMessage);
        });
    }

    [Fact]
    public async Task SaveRecipeCommand_Should_Create_Recipe_And_Navigate_Back()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var vm = sp.GetRequiredService<RecipeCreateViewModel>();

            await vm.OnAppearingAsync();

            vm.Recipe.Name = "maui created recipe";
            vm.Recipe.Description = "created from tests";
            vm.Recipe.Duration = TimeSpan.FromMinutes(25);
            vm.Recipe.RecipeType = RecipeType.MainDish;
            vm.Recipe.Ingredients.Add(new RecipeIngredientListModel
            {
                RecipeIngredientId = Guid.Empty,
                IngredientId = Ingredients.Lemon.Id.Value,
                IngredientName = Ingredients.Lemon.Name,
                IngredientImageUrl = Ingredients.Lemon.ImageUrl?.Value,
                Amount = 120,
                Unit = MeasurementUnit.Pieces
            });

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var created = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Name == vm.Recipe.Name);

            Assert.Equal(vm.Recipe.Description, created.Description);
            Assert.Single(created.Ingredients);
            Assert.True(navigation.BackNavigationCalled);
        });
    }

    [Fact]
    public async Task SaveRecipeCommand_Should_Not_Create_Recipe_When_Invalid()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var vm = sp.GetRequiredService<RecipeCreateViewModel>();

            await vm.OnAppearingAsync();

            vm.Recipe.Name = "invalid recipe";
            vm.Recipe.RecipeType = RecipeType.MainDish;

            var startCount = GetDbContext(sp).Recipes.Count();

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            Assert.Equal(startCount, GetDbContext(sp).Recipes.Count());
            Assert.False(navigation.BackNavigationCalled);
        });
    }

    [Fact]
    public async Task SaveRecipeCommand_Should_Show_Error_And_Stay_Open_When_Ingredient_Was_Deleted()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var alert = (TestAlertService)sp.GetRequiredService<IAlertService>();
            var vm = sp.GetRequiredService<RecipeCreateViewModel>();
            var unusedId = Ingredients.Unused.Id;

            await vm.OnAppearingAsync();

            vm.Recipe.Name = "recipe with a deleted ingredient";
            vm.Recipe.Duration = TimeSpan.FromMinutes(25);
            vm.Recipe.RecipeType = RecipeType.MainDish;

            vm.SelectedNewIngredient = vm.Ingredients.Single(x => x.Id == unusedId);
            vm.IngredientAmountNew.Amount = 1;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;
            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            await GetDbContext(sp).Ingredients.Where(i => i.Id == unusedId).ExecuteDeleteAsync();

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            Assert.Equal(IngredientErrors.IngredientNotFoundError(unusedId).ToLocalizedMessage(), alert.Message);
            Assert.Empty(messenger.SentMessages);
            Assert.False(navigation.BackNavigationCalled);
        });
    }
}
