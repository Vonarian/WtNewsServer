using AngleSharp;
using WtNewsServer.Models;

namespace WtNewsServer.Services;

public class NewsScraper(HttpClient httpClient)
{
    private const string NewsUrl = "https://warthunder.com/en/news";
    private const string RootUrl = "https://warthunder.com";
    public async Task<List<NewsItem>> ScrapeAsync(CancellationToken ct = default)
    {
        var html = await httpClient.GetStringAsync(NewsUrl, cancellationToken: ct);
        var config = Configuration.Default;
        using var context = BrowsingContext.New(config);
        using var document = await context.OpenAsync(req => req.Content(html), ct);
        var items = document.QuerySelectorAll(".showcase__content-wrapper .showcase__item");
        var results = new List<NewsItem>(); foreach (var item in items)
        {
            var rawHref = item.QuerySelector(".widget__link")?.GetAttribute("href") ?? "";
            var link = RootUrl + rawHref.Replace("//", "");

            var rawImg = item.QuerySelector(".widget__poster-media")?.GetAttribute("data-src") ?? "";
            var imageUrl = ("https://" + rawImg).Replace("https:////", "https://");

            var title = item.QuerySelector(".widget__title")?.TextContent.Trim() ?? "";
            var description = item.QuerySelector(".widget__comment")?.TextContent.Trim() ?? "";
            var date = item.QuerySelector(".widget__meta .widget-meta__item--right")?.TextContent.Trim() ?? "";

            bool isDev = IsDevPost(link, title, description);

            results.Add(new NewsItem(
                Title: title,
                Description: description,
                ImageUrl: imageUrl,
                Date: date,
                Link: link,
                IsNews: true,
                Dev: isDev
            ));
        }

        return results;
    }
    private static bool IsDevPost(string link, string title, string description) =>
        link.Contains("development", StringComparison.OrdinalIgnoreCase) ||
        link.Contains("planned", StringComparison.OrdinalIgnoreCase) ||
        title.Contains("teaser", StringComparison.OrdinalIgnoreCase) ||
        title.Contains("trailer", StringComparison.OrdinalIgnoreCase) ||
        title.Contains("major", StringComparison.OrdinalIgnoreCase) ||
        description.Contains("major update", StringComparison.OrdinalIgnoreCase);
}