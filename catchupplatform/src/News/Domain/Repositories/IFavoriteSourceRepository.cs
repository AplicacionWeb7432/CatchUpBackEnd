using System.Collections;
using catchupplatform.News.Domain.Model.Aggregates;
using catchupplatform.Shared.Domain.Repositories;

namespace catchupplatform.News.Domain.Repositories;

public interface IFavoriteSourceRepository : IBaseRepository<FavoriteSource>
{
    Task<IEnumerable<FavoriteSource>> FindByNewsApiKeyAsync(string newsApiKey);
    
    Task <FavoriteSource?> FindByNewsApiKeyAndSourceIdAsync(string newsApiKey, string sourceId);
    
}