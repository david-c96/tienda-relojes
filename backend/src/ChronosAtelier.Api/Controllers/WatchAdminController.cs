using ChronosAtelier.Application.Abstractions.Services;
using ChronosAtelier.Application.Contracts.Uploads;
using Microsoft.AspNetCore.Mvc;

namespace ChronosAtelier.Api.Controllers;

[ApiController]
[Route("api/watches")]
public sealed class WatchAdminController(IWatchAdminService watchAdminService) : ControllerBase
{
    [HttpPut("{id:guid}/image")]
    [ProducesResponseType(typeof(WatchImageAssignmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AssignImage(Guid id, [FromBody] AssignWatchImageRequestDto request, CancellationToken cancellationToken)
    {
        var result = await watchAdminService.AssignImageAsync(id, request.ImageUrl, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }
}
