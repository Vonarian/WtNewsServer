using WtNewsServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Registers WtNewsScraper AND configures a managed HttpClient for it
builder.Services.AddHttpClient<Scraper>(client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("WtNewsServer/1.0");
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();