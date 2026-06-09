using App.Contracts.BLL;
using App.DTO.v1;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[ApiController]
[Route("/api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class IngredientsController : ControllerBase
{
    private readonly IAppBLL _bll;

    public IngredientsController(IAppBLL bll)
    {
        _bll = bll;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IngredientDto>>> GetIngredients()
    {
        var ingredients = await _bll.Ingredients.GetAllAsync();
        return Ok(ingredients);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IngredientDto>> GetIngredient(Guid id)
    {
        var ingredient = await _bll.Ingredients.GetByIdAsync(id);
        if (ingredient == null) return NotFound();
        return Ok(ingredient);
    }
}
