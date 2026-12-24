using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Ingredients.Models;
using CookBook.Domain;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Ingredients.ValueObjects;

namespace CookBook.Application.Ingredients.Commands;

public record UpdateIngredientCommand(IngredientUpdateRequest Request) : ICommand<IngredientId>;

internal sealed class UpdateIngredientCommandHandler(IRepository<Ingredient, IngredientId> repository)
    : ICommandHandler<UpdateIngredientCommand, IngredientId>
{
    public async Task<Result<IngredientId>> Handle(UpdateIngredientCommand request, CancellationToken cancellationToken)
    {
        var result = await repository.GetByIdAsync(request.Request.Id)
            .EnsureNotNullNotFound(IngredientErrors.IngredientNotFoundError(new IngredientId(request.Request.Id)))
            .Tap(ingredient => request.Request.Name is null
                ? Result.Success()
                : ingredient.UpdateName(request.Request.Name))
            .Tap(ingredient => request.Request.Description is null
                ? Result.Success()
                : ingredient.UpdateDescription(request.Request.Description))
            // Unlike the other fields, a missing image means that the ingredient has no image, so that it can be removed.
            .Tap(ingredient => ingredient.UpdateImageUrl(request.Request.ImageUrl));

        return result.Map(ingredient => ingredient.Id);
    }
}
