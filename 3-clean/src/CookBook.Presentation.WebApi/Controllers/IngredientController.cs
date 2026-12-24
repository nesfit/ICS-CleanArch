using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Commands;
using CookBook.Application.Ingredients.Models;
using CookBook.Application.Ingredients.Queries;
using CookBook.Application.Shared;
using CookBook.Domain;
using CookBook.Domain.Ingredients.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.Presentation.WebApi.Controllers;

[ApiController]
[Route("ingredient")]
public class IngredientController : ControllerBase
{
    private readonly IMediator _mediator;

    public IngredientController(IMediator mediator)
    {
        _mediator = mediator;
    }
        
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IngredientResponse>> GetById(Guid id)
    {
        var ingredientId = new IngredientId(id);
        var result = await _mediator.Send(new GetIngredientDetailQuery(ingredientId));
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        return NotFound(result.Error);
    }
    
    [HttpGet(Name = "GetList")]
    public async Task<ActionResult<PagedResult<IngredientListResponse>>> GetList(
        [FromQuery] IngredientFilter filter,
        [FromQuery] PagingOptions paging)
    {
        var result = await _mediator.Send(new GetIngredientListQuery(filter, paging));
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        return BadRequest(result.Error);
    }
    
    [HttpPost(Name = "CreateIngredient")]
    public async Task<ActionResult<Guid>> Create(
        [FromBody] IngredientCreateRequest request)
    {
        Result<IngredientId> result = await _mediator.Send(new CreateIngredientCommand(request));
        if (result.IsSuccess)
        {
            return Ok(result.Value.Value);
        }
        return BadRequest(result.Error);
    }
    
    [HttpPut(Name = "UpdateIngredient")]
    public async Task<ActionResult<IngredientId>> Update(IngredientUpdateRequest request)
    {
        var result = await _mediator.Send(new UpdateIngredientCommand(request));
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }
        return BadRequest(result.Error);
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteAsync(Guid id)
    {
        var ingredientId = new IngredientId(id);
        var result = await _mediator.Send(new DeleteIngredientCommand(ingredientId));
        if (result.IsSuccess)
        {
            return NoContent();
        }
        return NotFound(result.Error);
    }
}
