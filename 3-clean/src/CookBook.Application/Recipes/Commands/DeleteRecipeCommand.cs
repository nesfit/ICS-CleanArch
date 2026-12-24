using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Domain;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.Recipes.Commands;

public record DeleteRecipeCommand(RecipeId Id) : ICommand;

internal sealed class DeleteRecipeCommandHandler(IRepository<Recipe, RecipeId> repository) : ICommandHandler<DeleteRecipeCommand>
{
    public async Task<Result> Handle(DeleteRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = await repository.GetByIdAsync(request.Id);
        if (recipe is null)
        {
            return Result.Failure(RecipeErrors.RecipeNotFoundError(request.Id));
        }
        
        var deleteResult = recipe.Delete();
        if (deleteResult.IsFailure)
        {
            return deleteResult;
        }
           
        repository.Delete(recipe);

        return Result.Success();
    }
}
