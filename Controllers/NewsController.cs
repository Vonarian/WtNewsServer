using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WtNewsServer.Data;
using WtNewsServer.Models;
using WtNewsServer.Services;

namespace WtNewsServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsController(NewsDbContext db, NewsSyncService syncService) : ControllerBase
{
    // GET /api/news — Reads from SQLite only (fast, no scraping)
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var articles = await db.NewsArticles
            .AsNoTracking()
            .OrderByDescending(a => a.FirstSeenUtc)
            .ThenBy(a => a.Id) // Keeps homepage order for items scraped in the same batch
            .ToListAsync(ct);

        return Ok(articles);
    }

    // POST /api/news/refresh — Scrapes War Thunder and saves only NEW articles
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken ct)
    {
        var added = await syncService.SyncAsync(ct);
        return Ok(new { Added = added.Count, NewArticles = added });
    }
}