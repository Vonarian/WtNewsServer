using Microsoft.EntityFrameworkCore;
using WtNewsServer.Data;
using WtNewsServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Registers WtNewsScraper AND configures a managed HttpClient for it
builder.Services.AddHttpClient<Scraper>(client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("WtNewsServer/1.0");
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddControllers();

builder.Services.AddDbContext<NewsDbContext>(options =>
    options.UseSqlite("Data Source=wtnews.db"));


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NewsDbContext>();
    db.Database.EnsureCreated();
}

app.MapControllers();
app.Run();