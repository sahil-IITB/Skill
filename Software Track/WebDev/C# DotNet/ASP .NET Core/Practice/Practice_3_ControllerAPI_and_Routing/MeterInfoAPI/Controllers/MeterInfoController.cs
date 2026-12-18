using FluentValidation;
using MeterInfoAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeterInfoAPI.Controllers;

/// <summary>Manages meters stored in memory for the lifetime of the application.</summary>
[ApiController]
[Route("api/meters")]
public class MeterInfoController : ControllerBase
{
    // Shared across requests until the application stops.
    private static readonly List<MeterInfo> Meters = new();
    private readonly IValidator<MeterInfo> _validator;
    private static int nextId = 1;

    /// <summary>Creates the meter controller.</summary>
    /// <param name="validator">Validates meters before creation and replacement.</param>
    public MeterInfoController(IValidator<MeterInfo> validator)
    {
        _validator = validator;
    }

    /// <summary>List all meters.</summary>
    /// <returns>Returns all meters, or an empty array if none exist.</returns>
    /// <response code="200">Returns all meters, or an empty array if none exist.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<MeterInfo>),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

    public ActionResult<IEnumerable<MeterInfo>> GetAll()
    {
        return Ok(Meters);
    }

    /// <summary>Get a meter by ID.</summary>
    /// <param name="id">The numeric ID assigned when the meter was created.</param>
    /// <returns>Returns the requested meter.</returns>
    /// <response code="200">Returns the requested meter.</response>
    /// <response code="404">No meter has the requested ID.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MeterInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

    public ActionResult<MeterInfo> GetById(int id)
    {
        var meter = Meters.Find(m => m.ID == id);
        if (meter == null)
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title:"Meter Not Found",
                detail:$"Meter with ID {id} does not exist.",
                instance:HttpContext.Request.Path
            );

        return Ok(meter);
    }

    /// <summary>Create a meter.</summary>
    /// <param name="meter">The meter to create. The server assigns its ID.</param>
    /// <returns>Returns the created meter and its URL in the Location header.</returns>
    /// <response code="201">Returns the created meter and its URL in the Location header.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpPost]
    [ProducesResponseType(typeof(MeterInfo), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MeterInfo>> Add(MeterInfo meter)
    {
        var result = await _validator.ValidateAsync(meter);

        foreach (var error in result.Errors)
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        meter.ID = nextId++;
        Meters.Add(meter);

        return CreatedAtAction(nameof(GetById), new { id = meter.ID }, meter);
    }

    /// <summary>Replace an existing meter.</summary>
    /// <param name="id">The numeric ID of the meter to replace.</param>
    /// <param name="meter">The full replacement. Omit the ID or use the route ID. Omitted optional fields reset to their defaults.</param>
    /// <returns>The meter was replaced.</returns>
    /// <response code="204">The meter was replaced.</response>
    /// <response code="400">The request body is invalid or its ID conflicts with the route ID.</response>
    /// <response code="404">No meter has the requested ID.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Edit(int id, MeterInfo meter)
    {
        var result = await _validator.ValidateAsync(meter);

        foreach (var error in result.Errors)
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

        if (meter.ID != 0 && meter.ID != id)
            ModelState.AddModelError(nameof(meter.ID), "The meter ID must match the route ID.");

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        int index = Meters.FindIndex(m => m.ID == id);
        if (index == -1)
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title:"Meter Not Found",
                detail:$"Meter with ID {id} does not exist.",
                instance:HttpContext.Request.Path
            );

        meter.ID = id;
        Meters[index] = meter;

        return NoContent();
    }

    /// <summary>Delete a meter.</summary>
    /// <param name="id">The numeric ID of the meter to delete.</param>
    /// <returns>The meter was deleted.</returns>
    /// <response code="204">The meter was deleted.</response>
    /// <response code="404">No meter has the requested ID.</response>
    /// <response code="500">An unexpected server error occurred.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

    public IActionResult Delete(int id)
    {
        var meter = Meters.Find(m => m.ID == id);
        if (meter == null)
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title:"Meter Not Found",
                detail:$"Meter with ID {id} does not exist.",
                instance:HttpContext.Request.Path
            );

        Meters.Remove(meter);
        return NoContent();
    }
}
