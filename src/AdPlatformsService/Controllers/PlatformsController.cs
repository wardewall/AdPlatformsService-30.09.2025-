using AdPlatformsService.Contracts.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AdPlatformsService.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PlatformsController : ControllerBase
{
    private readonly ISearchService _searchService;

    public PlatformsController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data", "text/plain")]
    public async Task<IActionResult> Upload([FromForm] IFormFile? file)
    {
        Stream? stream = null;

        if (file != null)
        {
            if (file.Length == 0) return BadRequest("Empty file");
            stream = file.OpenReadStream();
        }
        else
        {
            // Fallback: raw body as text/plain
            if (!Request.ContentType?.Contains("text/plain", StringComparison.OrdinalIgnoreCase) ?? true)
            {
                return BadRequest("Provide file via multipart/form-data or raw text/plain body");
            }
            stream = Request.Body;
        }

        using (stream)
        {
            _searchService.LoadFromStream(stream);
        }

        return Ok();
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string location)
    {
        if (string.IsNullOrWhiteSpace(location))
        {
            return BadRequest("location is required");
        }

        var platforms = _searchService.Search(location);
        return Ok(platforms);
    }
}


