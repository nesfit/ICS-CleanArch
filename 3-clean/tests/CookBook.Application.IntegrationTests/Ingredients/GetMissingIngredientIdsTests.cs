using CookBook.Application.IntegrationTests.Infrastructure;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Infrastructure.Repositories;

namespace CookBook.Application.IntegrationTests.Ingredients;

public class GetMissingIngredientIdsTests : BaseIntegrationTest
{
    [Fact]
    public async Task AllExist_ReturnsNothing()
    {
        var ids = Ingredients.All.Select(ingredient => ingredient.Id).ToList();

        var missingIds = await new EfIngredientRepository(DbContext).GetMissingIdsAsync(ids);

        Assert.Empty(missingIds);
    }

    [Fact]
    public async Task SomeAreMissing_ReturnsThemInOriginalOrder()
    {
        var firstMissing = new IngredientId(Guid.NewGuid());
        var secondMissing = new IngredientId(Guid.NewGuid());
        var existing = Ingredients.All.First().Id;

        var missingIds = await new EfIngredientRepository(DbContext)
            .GetMissingIdsAsync([firstMissing, existing, secondMissing]);

        Assert.Equal([firstMissing, secondMissing], missingIds);
    }

    [Fact]
    public async Task ManyIds_SendsOneQuery()
    {
        var ids = Ingredients.All.Select(ingredient => ingredient.Id).ToList();

        await new EfIngredientRepository(DbContext).GetMissingIdsAsync(ids);

        Assert.True(ids.Count > 1);
        Assert.Equal(1, QueryCounter.Count);
    }
}
