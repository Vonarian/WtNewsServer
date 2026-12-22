using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WtNewsServer.Data;
using WtNewsServer.Models;
using WtNewsServer.Services;

namespace WtNewsServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsController(NewsDbContext db, Scraper scraper) : ControllerBase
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
        var scraped = await scraper.ScrapeAsync(ct);

        var scrapedLinks = scraped.Select(x => x.Link).ToList();

        var existingLinks = await db.NewsArticles
            .Where(a => scrapedLinks.Contains(a.Link))
            .Select(a => a.Link)
            .ToHashSetAsync(ct);

        var now = DateTime.UtcNow;
        var newArticles = scraped
            .Where(item => !existingLinks.Contains(item.Link))
            .Select(item => new NewsArticle
            {
                Title = item.Title,
                Description = item.Description,
                ImageUrl = item.ImageUrl,
                Date = item.Date,
                Link = item.Link,
                IsNews = item.IsNews,
                Dev = item.Dev,
                FirstSeenUtc = now
            })
            .ToList();

        if (newArticles.Count > 0)
        {
            db.NewsArticles.AddRange(newArticles);
            await db.SaveChangesAsync(ct);
        }

        return Ok(new
        {
            Scraped = scraped.Count,
            Added = newArticles.Count,
            NewArticles = newArticles
        });
    }
}