using catchupplatform.News.Domain.Model.Aggregates;
using catchupplatform.News.Interfaces.REST.Resources;

namespace catchupplatform.News.Interfaces.REST.Transform;

public static class FavoriteSourceResourceFromEntityAssembler
{
    public static FavoriteSourceResource ToResourceFromEntity(FavoriteSource entity) =>
        new FavoriteSourceResource(entity.Id, entity.NewsApiKey, entity.SourceId);
    
}