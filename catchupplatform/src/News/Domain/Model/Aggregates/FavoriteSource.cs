using catchupplatform.News.Application.CommandServices;
using catchupplatform.News.Domain.Model.Commands;

namespace catchupplatform.News.Domain.Model.Aggregates;

public partial class FavoriteSource
{
    public int Id { get; }
    public string NewsApiKey { get; private set; }
    public string SourceId { get; private set; }

    protected FavoriteSource()
    {
        NewsApiKey = string.Empty;
        SourceId = string.Empty;
    }

    public FavoriteSource(string newsApiKey, string sourceId)
    {
        NewsApiKey = newsApiKey;
        sourceId = sourceId;
    }

    public FavoriteSource(CreateFavoriteSourceCommand command)
    {
        NewsApiKey = command.NewsApiKey;
        SourceId = command.SourceId;
    }
}