using Microsoft.AspNetCore.Mvc;
using UnitConversion.API.Models;
using UnitConversion.API.Services;

// Harsh: thin controller — all logic is in ConversionService.
// Controller's only job is HTTP in/out and error mapping. Nothing else.

namespace UnitConversion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversionsController(IConversionService conversionService) : ControllerBase
{
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryInfo>), StatusCodes.Status200OK)]
    public IActionResult GetCategories() => Ok(conversionService.GetCategories());

    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConversionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConversionRequest request)
    {
        try
        {
            return Ok(conversionService.Convert(request));
        }
        catch (ArgumentException ex)
        {
            // Harsh: bad input = 400, not 500. Keeps the error clear for the caller.
            return BadRequest(new { error = ex.Message });
        }
    }
}
