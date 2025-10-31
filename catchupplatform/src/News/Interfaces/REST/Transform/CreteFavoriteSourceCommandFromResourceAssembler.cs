using catchupplatform.News.Domain.Model.Commands;
using catchupplatform.News.Interfaces.REST.Resources;
namespace catchupplatform.News.Interfaces.REST.Transform;

public static class CreateFavoriteSourceCommandFromResourceAssembler
{
    public static CreateFavoriteSourceCommand ToCommandFromResource(CreateFavoriteSourceResource resource) =>
        new CreateFavoriteSourceCommand(resource.NewsApiKey, resource.SourceId);
}