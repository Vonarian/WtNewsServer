namespace WtNewsServer.Models;


public record NewsItem(
    string Title,
    string Description,
    string ImageUrl,
    string Date,
    string Link,
    bool IsNews,
    bool Dev
);