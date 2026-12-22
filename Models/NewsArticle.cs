namespace WtNewsServer.Models;

public class NewsArticle
{
    public int Id { get; set; } // Auto-increment Primary Key by convention
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string ImageUrl { get; set; }
    public required string Date { get; set; }
    public required string Link { get; set; }
    public bool IsNews { get; set; } = true;
    public bool Dev { get; set; }
    public DateTime FirstSeenUtc { get; set; } = DateTime.UtcNow;
}