using Microsoft.AspNetCore.Mvc;
using WtNewsServer.Services;
namespace WtNewsServer.Controllers;

[ApiController]
[Route("news")]
public class NewsController(Scraper scraper) : ControllerBase
{
    private readonly Scraper _scraper = scraper;
    [HttpGet]
    public async Task<IActionResult> GetNews(CancellationToken ct)
    {
        var news = await _scraper.ScrapeAsync(ct);
        return Ok(news);
    }
}