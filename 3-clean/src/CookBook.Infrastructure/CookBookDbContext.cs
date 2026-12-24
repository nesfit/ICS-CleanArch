using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure;

public class CookBookDbContext(DbContextOptions<CookBookDbContext> options) : DbContext(options), ICookBookDbContext
{
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<RecipeIngredient> IngredientInRecipe => Set<RecipeIngredient>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CookBookDbContext).Assembly);
    }
}
