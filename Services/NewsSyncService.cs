using Microsoft.EntityFrameworkCore;
using WtNewsServer.Data;
using WtNewsServer.Models;

namespace WtNewsServer.Services;

public class NewsSyncService(NewsDbContext db, NewsScraper scraper)
{
    public async Task<List<NewsArticle>> SyncAsync(CancellationToken ct = default)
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

        return newArticles;
    }
}