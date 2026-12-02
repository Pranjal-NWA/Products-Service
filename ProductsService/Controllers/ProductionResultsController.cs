using Microsoft.AspNetCore.Mvc;
using ProductsService.DTOs;
using ProductsService.Exceptions;
using ProductsService.Services;

namespace ProductsService.Controllers;

[ApiController]
[Route("api/v1/production-results")]
public class ProductionResultsController : ControllerBase
{
    private const int MaxIdLength = 128;
    private readonly IProductionResultsService _service;

    public ProductionResultsController(IProductionResultsService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ProductionResultsResponse>> Get(
        [FromQuery(Name = "prop_id")] string? propId,
        [FromQuery(Name = "client_id")] string? clientId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(propId))
            return BadRequest(new { error = "prop_id is required" });

        if (string.IsNullOrWhiteSpace(clientId))
            return BadRequest(new { error = "client_id is required" });

        var normalizedPropId = propId.Trim();
        var normalizedClientId = clientId.Trim();

        if (normalizedPropId.Length > MaxIdLength)
            return BadRequest(new { error = "prop_id is too long" });

        if (normalizedClientId.Length > MaxIdLength)
            return BadRequest(new { error = "client_id is too long" });

        try
        {
            var result = await _service.GetByPropIdAsync(
                normalizedPropId,
                normalizedClientId,
                cancellationToken);

            return result is null
                ? NotFound(new { error = "No record found for the supplied prop_id and client_id" })
                : Ok(result);
        }
        catch (ApiException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }

    [HttpGet("list")]
    public async Task<ActionResult<List<ProductionResultsResponse>>> GetByClient(
        [FromQuery(Name = "client_id")] string? clientId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(clientId))
            return BadRequest(new { error = "client_id is required" });

        var normalizedClientId = clientId.Trim();
        if (normalizedClientId.Length > MaxIdLength)
            return BadRequest(new { error = "client_id is too long" });

        try
        {
            var results = await _service.GetByClientIdAsync(
                normalizedClientId,
                cancellationToken);
            return Ok(results);
        }
        catch (ApiException ex)
        {
            return StatusCode(ex.StatusCode, new { error = ex.Message });
        }
    }
}
