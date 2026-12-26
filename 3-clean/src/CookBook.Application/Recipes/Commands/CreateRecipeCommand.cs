using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes.Models;
using CookBook.Domain;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.Recipes.Commands;

public record CreateRecipeCommand(RecipeCreateRequest Request) : ICommand<RecipeId>;

internal sealed class CreateRecipeCommandHandler(
    IRepository<Recipe, RecipeId> repository,
    IIngredientRepository ingredientRepository) : ICommandHandler<CreateRecipeCommand,RecipeId>
{
    public async Task<Result<RecipeId>> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        var ingredients = (request.Request.Ingredients ?? [])
            .Select(i => new RecipeIngredientData(i.IngredientId, i.Amount, i.Unit))
            .ToList();

        // One query for all ingredients. A query in a loop would be sent once for each of them.
        var missingIds = await ingredientRepository.GetMissingIdsAsync(ingredients.Select(i => i.IngredientId).ToList());
        if (missingIds.Count > 0)
            return Result.Failure<RecipeId>(IngredientErrors.IngredientNotFoundError(missingIds[0]));

        var result = Recipe.Create(
            request.Request.Name,
            request.Request.Description,
            request.Request.ImageUrl,
            request.Request.Duration,
            request.Request.Type,
            ingredients
        );
        
        if (result.IsFailure)
            return Result.Failure<RecipeId>(result.Error);
        
        var createdRecipeId = repository.Add(result.Value);
        return Result.Success(createdRecipeId);
    }
}
