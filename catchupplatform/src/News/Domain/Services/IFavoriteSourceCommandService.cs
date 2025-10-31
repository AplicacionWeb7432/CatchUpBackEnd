using catchupplatform.News.Domain.Model.Aggregates;
using catchupplatform.News.Domain.Model.Commands;

namespace catchupplatform.News.Domain.Servicies;

public interface IFavoriteSourceCommandService
{
    Task<FavoriteSource?> Handle(CreateFavoriteSourceCommand command);
    
}