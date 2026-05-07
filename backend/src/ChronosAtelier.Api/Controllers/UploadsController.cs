using ChronosAtelier.Application.Abstractions.Services;
using ChronosAtelier.Application.Contracts.Uploads;
using Microsoft.AspNetCore.Mvc;

namespace ChronosAtelier.Api.Controllers;

[ApiController]
[Route("api/uploads")]
public sealed class UploadsController(IFileStorageService fileStorageService) : ControllerBase
{
    [HttpPost("product-image")]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadProductImage([FromForm] IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { error = "A file is required." });
        }

        try
        {
            await using var stream = file.OpenReadStream();
            var stored = await fileStorageService.SaveProductImageAsync(stream, file.FileName, file.ContentType, cancellationToken);
            return Ok(stored);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }
}
