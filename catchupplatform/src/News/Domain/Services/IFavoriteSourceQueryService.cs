using catchupplatform.News.Domain.Model.Aggregates;
using catchupplatform.News.Domain.Model.Commands;
using catchupplatform.News.Domain.Model.Queries;

namespace catchupplatform.News.Domain.Servicies;

public interface IFavoriteSourceQueryService
{
    Task<FavoriteSource?> Handle(GetFavoriteSourceByIdQuery query);

    Task<IEnumerable<FavoriteSource>> Handle(GetAllFavoriteSourceByNewsApiKeyQuery query);
    
    Task<FavoriteSource?> Handle(GetFavoriteSourceByNewsApiKeyAndSourceIdQuery query);  
}