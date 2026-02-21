using Microsoft.AspNetCore.Mvc;
using SpaceNews.api.Models;
using SpaceNews.api.Services;

namespace SpaceNews.api.Controllers;

[ApiController]
[Route("[controller]")]
public class AstronomyPictureOfTheDayController : ControllerBase
{
    private readonly ILogger<AstronomyPictureOfTheDayController> _logger;

    public AstronomyPictureOfTheDayController(
        ILogger<AstronomyPictureOfTheDayController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] PictureOfTheDayRequest request,
        [FromServices] AstronomyPictureOfTheDayService service)
    {
        PictureOfTheDayResponse? article = await service.GetPictureOfTheDayAsync(request);

        if (article == null)
        {
            _logger.LogInformation("No Picture Of The Day Found");
            return (StatusCode(500, "No Picture Of The Day Found"));
        }
        
        return Ok(article);
    }

    [HttpGet("image")]
    public async Task<IActionResult> GetImage(
        string imageUrl,
        [FromServices] AstronomyPictureOfTheDayService service)
    {
        byte[]? image = await service.GetImageAsync(imageUrl);

        if (image == null)
        {
            return NotFound();
        }
        
        return File(image, "image/png");
    }
}
