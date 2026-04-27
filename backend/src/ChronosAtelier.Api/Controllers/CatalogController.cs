using ChronosAtelier.Application.Abstractions.Services;
using ChronosAtelier.Application.Contracts.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace ChronosAtelier.Api.Controllers;

[ApiController]
[Route("api/catalog")]
public sealed class CatalogController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet("home")]
    [ProducesResponseType(typeof(CatalogHomeDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHome(CancellationToken cancellationToken)
    {
        var response = await catalogService.GetHomeAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("brands")]
    [ProducesResponseType(typeof(IReadOnlyList<BrandDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBrands(CancellationToken cancellationToken)
    {
        var response = await catalogService.GetBrandsAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("watches")]
    [ProducesResponseType(typeof(IReadOnlyList<CatalogItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWatches([FromQuery] CatalogQuery query, CancellationToken cancellationToken)
    {
        var response = await catalogService.SearchAsync(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet("watches/{slug}")]
    [ProducesResponseType(typeof(WatchDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWatch(string slug, CancellationToken cancellationToken)
    {
        var response = await catalogService.GetBySlugAsync(slug, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }
}
