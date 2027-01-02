using System.ComponentModel.DataAnnotations;

using Cineaste.Application.Posters;
using Cineaste.Application.Series;
using Cineaste.Posters;

namespace Cineaste.Endpoints;

public static class LimitedSeriesEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointConventionBuilder MapLimitedSeriesEndpoints()
        {
            var limitedSeries = endpoints.MapGroup("/limited-series")
                .RequireAuthorization()
                .WithTags("Limited Series");

            limitedSeries.MapGet("/{id}", GetLimitedSeries)
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetLimitedSeries))
                .WithSummary("Get a limited series");

            limitedSeries.MapPost("/", AddLimitedSeries)
                .ProducesLimitedSeriesRequestValidationProblem()
                .ProducesSeriesKindNotFoundProblem()
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(AddLimitedSeries))
                .WithSummary("Add a limited series to the list");
            
            limitedSeries.MapPut("/{id}", UpdateLimitedSeries)
                .ProducesLimitedSeriesRequestValidationProblem()
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesSeriesKindNotFoundProblem()
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(UpdateLimitedSeries))
                .WithSummary("Update a limited series");

            limitedSeries.MapDelete("/{id}", RemoveLimitedSeries)
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveLimitedSeries))
                .WithSummary("Remove a limited series from the list");

            limitedSeries.MapPost("/{id}/convert-to-regular-series", ConvertToRegularSeries)
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(ConvertToRegularSeries))
                .WithSummary("Convert a limited series to a regular series");

            limitedSeries.MapPost("/{id}/tmdb/update-rating", UpdateLimitedSeriesTmdbRating)
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(UpdateLimitedSeriesTmdbRating))
                .WithSummary("Update a limited series TMDB rating");

            limitedSeries.MapGet("/{id}/poster", GetLimitedSeriesPoster)
                .ProducesPosterContentTypes()
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesLimitedSeriesPosterNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetLimitedSeriesPoster))
                .WithSummary("Get a poster for a limited series");

            limitedSeries.MapPut("/{id}/poster/file", SetLimitedSeriesPosterFromFile)
                .AcceptsMultipartFormData()
                .ProducesPosterProblems()
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetLimitedSeriesPosterFromFile))
                .WithSummary("Set a poster for a limited series from a file");

            limitedSeries.MapPut("/{id}/poster/url", SetLimitedSeriesPosterFromUrl)
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetLimitedSeriesPosterFromUrl))
                .WithSummary("Set a poster for a limited series from a URL");

            limitedSeries.MapDelete("/{id}/poster", RemoveLimitedSeriesPoster)
                .ProducesLimitedSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveLimitedSeriesPoster))
                .WithSummary("Remove a poster for a limited series");

            return limitedSeries;
        }
    }

    public static async Task<Ok<LimitedSeriesModel>> GetLimitedSeries(
        Guid id,
        LimitedSeriesService limitedSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var limitedSeries = await limitedSeriesService.GetLimitedSeries(
            principal.ListId, Id.For<LimitedSeries>(id), token);

        return TypedResults.Ok(limitedSeries.ToLimitedSeriesModel(posterUrlProvider));
    }

    public static async Task<Created<LimitedSeriesModel>> AddLimitedSeries(
        LimitedSeriesRequest request,
        LimitedSeriesService limitedSeriesService,
        IPosterUrlProvider posterUrlProvider,
        LinkGenerator linkGenerator,
        HttpContext httpContext,
        CancellationToken token)
    {
        var limitedSeries = await limitedSeriesService.AddLimitedSeries(
            httpContext.User.ListId, request.Validated(), token);

        var uri = linkGenerator.GetUriByName(httpContext, nameof(GetLimitedSeries), new { id = limitedSeries.Id });
        var limitedSeriesModel = limitedSeries.ToLimitedSeriesModel(posterUrlProvider);

        return TypedResults.Created(uri, limitedSeriesModel);
    }

    public static async Task<Ok<LimitedSeriesModel>> UpdateLimitedSeries(
        Guid id,
        LimitedSeriesRequest request,
        LimitedSeriesService limitedSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var limitedSeries = await limitedSeriesService.UpdateLimitedSeries(
            principal.ListId, Id.For<LimitedSeries>(id), request.Validated(), token);

        return TypedResults.Ok(limitedSeries.ToLimitedSeriesModel(posterUrlProvider));
    }

    public static async Task<NoContent> RemoveLimitedSeries(
        Guid id,
        LimitedSeriesService limitedSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await limitedSeriesService.RemoveLimitedSeries(principal.ListId, Id.For<LimitedSeries>(id), token);
        return TypedResults.NoContent();
    }

    public static async Task<Ok<RegularSeriesModel>> ConvertToRegularSeries(
        Guid id,
        LimitedSeriesService limitedSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var regularSeries = await limitedSeriesService.ConvertToRegularSeries(
            principal.ListId, Id.For<LimitedSeries>(id), token);

        return TypedResults.Ok(regularSeries.ToRegularSeriesModel(posterUrlProvider));
    }

    public static async Task<Ok<LimitedSeriesModel>> UpdateLimitedSeriesTmdbRating(
        Guid id,
        LimitedSeriesService limitedSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var limitedSeries = await limitedSeriesService.UpdateLimitedSeriesTmdbRating(
            principal.ListId, Id.For<LimitedSeries>(id), token);

        return TypedResults.Ok(limitedSeries.ToLimitedSeriesModel(posterUrlProvider));
    }

    public static async Task<FileContentHttpResult> GetLimitedSeriesPoster(
        Guid id,
        LimitedSeriesService limitedSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var poster = await limitedSeriesService.GetLimitedSeriesPoster(
            principal.ListId, Id.For<LimitedSeries>(id), token);
        return TypedResults.File(poster.Data, poster.ContentType);
    }

    public static async Task<Created> SetLimitedSeriesPosterFromFile(
        Guid id,
        [Required, Poster] IFormFile file,
        LimitedSeriesService limitedSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var limitedSeriesId = Id.For<LimitedSeries>(id);
        var content = new StreamableContent(file.OpenReadStream, file.Length, file.ContentType);

        var posterHash = await limitedSeriesService.SetLimitedSeriesPoster(
            principal.ListId, limitedSeriesId, content, token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(limitedSeriesId, posterHash));
    }

    public static async Task<Created> SetLimitedSeriesPosterFromUrl(
        Guid id,
        PosterUrlRequest request,
        LimitedSeriesService limitedSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var limitedSeriesId = Id.For<LimitedSeries>(id);

        var posterHash = await limitedSeriesService.SetLimitedSeriesPoster(
                principal.ListId, limitedSeriesId, request.Validated(), token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(limitedSeriesId, posterHash));
    }

    public static async Task<NoContent> RemoveLimitedSeriesPoster(
        Guid id,
        LimitedSeriesService limitedSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await limitedSeriesService.RemoveLimitedSeriesPoster(principal.ListId, Id.For<LimitedSeries>(id), token);
        return TypedResults.NoContent();
    }
}
