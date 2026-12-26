using CookBook.Common.Tests;
using CookBook.Infrastructure;
using CookBook.Application.Ingredients;
using CookBook.Application.Recipes;
using Microsoft.Extensions.DependencyInjection;

namespace CookBook.Application.IntegrationTests.Infrastructure;

public abstract class BaseIntegrationTest : IAsyncLifetime
{
    private SqliteApplicationTestHost _testHost = null!;
    private IServiceScope _scope = null!;

    protected CookBookDbContext DbContext { get; private set; } = null!;
    protected QueryCounter QueryCounter { get; private set; } = null!;
    protected IngredientService IngredientService { get; private set; } = null!;
    protected RecipeService RecipeService { get; private set; } = null!;
    protected IngredientTestDataSet Ingredients { get; private set; } = null!;
    protected RecipeTestDataSet Recipes { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        _testHost = await SqliteApplicationTestHost.CreateAsync();

        _scope = _testHost.Services.CreateScope();
        var scopedProvider = _scope.ServiceProvider;

        DbContext = scopedProvider.GetRequiredService<CookBookDbContext>();
        QueryCounter = scopedProvider.GetRequiredService<QueryCounter>();
        IngredientService = scopedProvider.GetRequiredService<IngredientService>();
        RecipeService = scopedProvider.GetRequiredService<RecipeService>();

        await DbContext.Database.EnsureCreatedAsync();

        Ingredients = IngredientTestData.CreateSet();
        Recipes = RecipeTestData.CreateSet(Ingredients);
        DbContext.AddRange(Ingredients.All);
        DbContext.AddRange(Recipes.All);
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();
        QueryCounter.Reset();
    }

    public async Task DisposeAsync()
    {
        _scope.Dispose();
        await _testHost.DisposeAsync();
    }
}
