using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Ingredients.Models;
using CookBook.Domain;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.ValueObjects;

namespace CookBook.Application.Ingredients.Commands;

public record CreateIngredientCommand(IngredientCreateRequest Request) : ICommand<IngredientId>;

internal sealed class CreateIngredientCommandHandler(IRepository<Ingredient, IngredientId> repository) : ICommandHandler<CreateIngredientCommand, IngredientId>
{
    public Task<Result<IngredientId>> Handle(CreateIngredientCommand request, CancellationToken cancellationToken) 
    {
        var result = Ingredient.Create(
            request.Request.Name,
            request.Request.Description,
            request.Request.ImageUrl)
            .Map(repository.Add);

        return Task.FromResult(result);
    }
}
