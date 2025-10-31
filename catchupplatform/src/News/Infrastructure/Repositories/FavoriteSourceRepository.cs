using catchupplatform.News.Domain.Model.Aggregates;
using catchupplatform.News.Domain.Model.Queries;
using catchupplatform.News.Domain.Repositories;
using catchupplatform.Shared.Infrastructure.EFC.Repositories;
using catchupplatform.Shared.Infrastructure.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace catchupplatform.News.Infrastructure.Repositories;

public class FavoriteSourceRepository(AppDbContext context) 
    : BaseRepository<FavoriteSource>(context), IFavoriteSourceRepository
{
    public async Task<IEnumerable<FavoriteSource>> FindByNewsApiKeyAsync(string newsApiKey)
    {
        return await Context.Set<FavoriteSource>().Where(f => f.NewsApiKey == newsApiKey).ToListAsync();
    }

    public async Task<FavoriteSource?> FindByNewsApiKeyAndSourceIdAsync(string newsApiKey, string sourceId)
    {
        return await Context.Set<FavoriteSource>()
            .FirstOrDefaultAsync(f => f.NewsApiKey == newsApiKey && f.SourceId == sourceId);
    }
}