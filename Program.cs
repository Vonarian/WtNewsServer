using WtNewsServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Registers WtNewsScraper AND configures a managed HttpClient for it
builder.Services.AddHttpClient<Scraper>(client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("WtNewsServer/1.0");
    client.Timeout = TimeSpan.FromSeconds(15);
});

var app = builder.Build();

app.MapGet("/", async (Scraper scraper, CancellationToken ct) =>
{
    var news = await scraper.ScrapeAsync(ct);
    return Results.Ok(news);
});

app.Run();