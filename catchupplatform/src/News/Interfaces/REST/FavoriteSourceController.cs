using System.Net.Mime;
using catchupplatform.News.Domain.Model.Aggregates;
using catchupplatform.News.Domain.Model.Queries;
using catchupplatform.News.Domain.Servicies;
using catchupplatform.News.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using catchupplatform.News.Interfaces.REST.Transform;
using Microsoft.Extensions.Localization;
using catchupplatform.Resources;

namespace catchupplatform.News.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Favorite Sources")]
public class FavoriteSourceController(
    IFavoriteSourceCommandService favoriteSourceCommandService,
    IFavoriteSourceQueryService favoriteSourceQueryService,
    IStringLocalizer<SharedResource> localizer
    ) : ControllerBase
{
    [HttpPost]
    [SwaggerOperation
    (Summary = "Create a favorite source",
        Description = "Create a favorite source",
        OperationId = "CreateFavoriteSource")]
    [SwaggerResponse(201, "The Favorite source was create", typeof(FavoriteSource))]
    [SwaggerResponse(400, "The Favorite Source was not create")]
    public async Task<ActionResult> CreateFavoriteSource([FromBody] CreateFavoriteSourceResource resource)
    {
        var createFavoriteSourceCommand = CreateFavoriteSourceCommandFromResourceAssembler.ToCommandFromResource(resource);

        try
        {


            var result = await favoriteSourceCommandService.Handle(createFavoriteSourceCommand);

            if (result is null) return Conflict(localizer["NewsFavoriteSourceDuplicated"].Value);

            return CreatedAtAction("CreateFavoriteSource", new { id = result.Id },
                FavoriteSourceResourceFromEntityAssembler.ToResourceFromEntity(result));
        }
        catch (Exception ex) when (ex.Message.Contains("already exists"))
        {
            return Conflict(localizer["NewsFavoriteSourceDuplicated"].Value);
        }
    }

    private async Task<ActionResult> GetAllFavotiteSourcesByNewsApiKey(string newsApiKey)
    {
        var getAllFavoriteSourcesByNewsApiKeyQuery = new GetAllFavoriteSourceByNewsApiKeyQuery(newsApiKey);
        var result = await favoriteSourceQueryService.Handle(getAllFavoriteSourcesByNewsApiKeyQuery);
        var resources = result.Select(FavoriteSourceResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }

    private async Task<ActionResult> GetFavoriteSourceByNewsApiKeyAndSourceId(string newsApiKey, string sourceId)
    {
        var getFavoriteSourceByNewsApiKeuAndSourceIdQuery = new GetFavoriteSourceByNewsApiKeyAndSourceIdQuery(newsApiKey, sourceId);
        var result = await favoriteSourceQueryService.Handle(getFavoriteSourceByNewsApiKeuAndSourceIdQuery);
        if (result is null) return NotFound();
        var resource = FavoriteSourceResourceFromEntityAssembler.ToResourceFromEntity(result);
        return Ok(resource);
    }

    [HttpGet]
    [SwaggerOperation(
        Summary = "Gets a favorite source according to parameteres",
        Description = "Gets a Favorite Source for given parameters",
        OperationId = "GetFavoriteSourceFromQuery"
    )]
    [SwaggerResponse(200, "Result was found", typeof(FavoriteSourceResource))]
    public async Task<ActionResult> GetFavoriteSourceFromEntity([FromQuery] string newsApiKey,
        [FromQuery] string sourceId = "")
    {
        return string.IsNullOrEmpty(sourceId)
            ? await GetAllFavotiteSourcesByNewsApiKey(newsApiKey)
            : await GetFavoriteSourceByNewsApiKeyAndSourceId(newsApiKey, sourceId);
    }

    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Gets a favorite source by id",
        Description = "Gets a favorite source for given favorite source identifier",
        OperationId = "GetFavoriteSourceById"
    )]
    public async Task<ActionResult> GetFavoriteSourceById(int id)
    {
        var getFavoriteSourceByIdQuery = new GetFavoriteSourceByIdQuery(id);
        var result = await favoriteSourceQueryService.Handle(getFavoriteSourceByIdQuery);
        if (result is null) return NotFound();
        var resource = FavoriteSourceResourceFromEntityAssembler.ToResourceFromEntity(result);
        return Ok(resource);
    }

}