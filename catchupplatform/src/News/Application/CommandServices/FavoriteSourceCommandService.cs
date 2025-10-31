using catchupplatform.News.Domain.Model.Aggregates;
using catchupplatform.News.Domain.Model.Commands;
using catchupplatform.News.Domain.Repositories;
using catchupplatform.News.Domain.Servicies;
using catchupplatform.Shared.Domain.Repositories;
namespace catchupplatform.News.Application.CommandServices;

public class FavoriteSourceCommandService(IFavoriteSourceRepository favoriteSourceRepository, IUnitOfWork unitOfWork)
    : IFavoriteSourceCommandService
{
    public async Task<FavoriteSource?> Handle(CreateFavoriteSourceCommand command)
    {
        var favoriteSource =
            await favoriteSourceRepository.FindByNewsApiKeyAndSourceIdAsync(command.NewsApiKey, command.SourceId);

        if (favoriteSource != null)
            throw new Exception("Favorite source with this sourid already exists");
        
        favoriteSource = new FavoriteSource(command);

        try
        {
            await favoriteSourceRepository.AddAsync(favoriteSource);
            await unitOfWork.CompleteAsync();
        }
        catch (Exception e)
        {
            return null;
        }

        return favoriteSource;
    }
}