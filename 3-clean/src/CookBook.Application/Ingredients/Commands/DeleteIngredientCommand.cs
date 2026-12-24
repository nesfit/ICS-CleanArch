using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Domain;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Ingredients.ValueObjects;

namespace CookBook.Application.Ingredients.Commands;

public record DeleteIngredientCommand(IngredientId Id) : ICommand;

internal sealed class DeleteIngredientCommandHandler(IRepository<Ingredient, IngredientId> repository, IRecipeRepository recipeRepository)
    : ICommandHandler<DeleteIngredientCommand>
{
    public async Task<Result> Handle(DeleteIngredientCommand request, CancellationToken cancellationToken)
    {
        return (await repository.GetByIdAsync(request.Id)
            .EnsureNotNullNotFound(IngredientErrors.IngredientNotFoundError(request.Id))
            .Bind(ingredient => Task.FromResult(Result.Success(new
            {
                Ingredient = ingredient,
                RecipesContainingThisIngredientCount = recipeRepository.GetRecipeCountByContainingIngredientId(request.Id)
            })))
            .Ensure(
                x => x.RecipesContainingThisIngredientCount == 0,
                x => IngredientErrors.IngredientIsUsedAndCanNotBeDeletedError(x.RecipesContainingThisIngredientCount))
            .Tap(x => repository.Delete(x.Ingredient)))
            .ToResult();
    }
}
