using CookBook.Common.Tests;
using CookBook.Domain.Recipes.Errors;
using CookBook.Presentation.MauiApp.IntegrationTests.MockedServices;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using CookBook.Presentation.MauiApplication.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Presentation.MauiApp.IntegrationTests.ViewModels.Recipes;

public class RecipeDetailViewModelTests : MauiTestsBase
{
    [Fact]
    public async Task LoadDataAsync_Should_Load_Recipe_Detail()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeDetailViewModel>();
            var seeded = Recipes.WithSingleIngredient;
            vm.Id = seeded.Id;

            await vm.OnAppearingAsync();

            Assert.NotNull(vm.Recipe);
            Assert.Equal(seeded.Name, vm.Recipe!.Name);
            Assert.Single(vm.Recipe.Ingredients);
        });
    }

    [Fact]
    public async Task DeleteCommand_Should_Delete_Recipe_And_Navigate_Back()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var vm = sp.GetRequiredService<RecipeDetailViewModel>();

            var seeded = Recipes.WithTwoIngredients;
            vm.Id = seeded.Id;
            await vm.OnAppearingAsync();

            await vm.DeleteCommand.ExecuteAsync(null);

            Assert.False(GetDbContext(sp).Recipes.Any(r => r.Id == vm.Id));
            Assert.True(navigation.BackNavigationCalled);
        });
    }

    [Fact]
    public async Task GoToEditCommand_Should_Navigate_When_Recipe_Is_Loaded()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var vm = sp.GetRequiredService<RecipeDetailViewModel>();

            var seeded = Recipes.WithSingleIngredient;
            vm.Id = seeded.Id;
            await vm.OnAppearingAsync();

            await vm.GoToEditCommand.ExecuteAsync(null);

            Assert.True(navigation.Navigated);
        });
    }

    [Fact]
    public async Task DeleteCommand_Should_Show_Error_And_Stay_Open_When_Recipe_Was_Deleted()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var alert = (TestAlertService)sp.GetRequiredService<IAlertService>();
            var vm = sp.GetRequiredService<RecipeDetailViewModel>();
            var recipeId = Recipes.WithSingleIngredient.Id;
            vm.Id = recipeId;
            await vm.OnAppearingAsync();

            await GetDbContext(sp).Recipes.Where(r => r.Id == recipeId).ExecuteDeleteAsync();

            await vm.DeleteCommand.ExecuteAsync(null);

            Assert.Equal(RecipeErrors.RecipeNotFoundError(recipeId).ToLocalizedMessage(), alert.Message);
            Assert.Empty(messenger.SentMessages);
            Assert.False(navigation.BackNavigationCalled);
        });
    }

    [Fact]
    public async Task AddReviewCommand_Should_Show_Error_And_Keep_Review_When_Recipe_Was_Deleted()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var alert = (TestAlertService)sp.GetRequiredService<IAlertService>();
            var vm = sp.GetRequiredService<RecipeDetailViewModel>();
            var recipeId = Recipes.WithSingleIngredient.Id;
            vm.Id = recipeId;
            await vm.OnAppearingAsync();
            var reviewCount = vm.Reviews.Count;

            vm.ReviewNew.Description = "very good";
            await GetDbContext(sp).Recipes.Where(r => r.Id == recipeId).ExecuteDeleteAsync();

            await vm.AddReviewCommand.ExecuteAsync(null);

            Assert.Equal(RecipeErrors.RecipeNotFoundError(recipeId).ToLocalizedMessage(), alert.Message);
            Assert.Equal(reviewCount, vm.Reviews.Count);
            Assert.Equal("very good", vm.ReviewNew.Description);
        });
    }

    [Fact]
    public async Task RemoveReviewCommand_Should_Show_Error_And_Keep_Review_When_Recipe_Was_Deleted()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var alert = (TestAlertService)sp.GetRequiredService<IAlertService>();
            var vm = sp.GetRequiredService<RecipeDetailViewModel>();
            var recipeId = Recipes.WithSingleIngredient.Id;
            vm.Id = recipeId;
            await vm.OnAppearingAsync();

            vm.ReviewNew.Description = "very good";
            await vm.AddReviewCommand.ExecuteAsync(null);
            var review = vm.Reviews.Single(r => r.Description == "very good");

            var db = GetDbContext(sp);
            db.ChangeTracker.Clear();
            await db.Recipes.Where(r => r.Id == recipeId).ExecuteDeleteAsync();

            await vm.RemoveReviewCommand.ExecuteAsync(review);

            Assert.Equal(RecipeErrors.RecipeNotFoundError(recipeId).ToLocalizedMessage(), alert.Message);
            Assert.Contains(review, vm.Reviews);
        });
    }
}
