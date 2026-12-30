using Cineaste.Application.Posters;
using Cineaste.Application.Series;

namespace Cineaste.Endpoints;

public static class RegularSeriesEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointConventionBuilder MapRegularSeriesEndpoints()
        {
            var regularSeries = endpoints.MapGroup("/regular-series")
                .RequireAuthorization()
                .WithTags("Series");

            regularSeries.MapGet("/{id}", GetRegularSeries)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetRegularSeries))
                .WithSummary("Get a regular series");

            regularSeries.MapPost("/", AddRegularSeries)
                .ProducesSeriesRequestValidationProblem()
                .ProducesSeriesKindNotFoundProblem()
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(AddRegularSeries))
                .WithSummary("Add a regular series to the list");

            regularSeries.MapPut("/{id}", UpdateRegularSeries)
                .ProducesSeriesRequestValidationProblem()
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSeriesKindNotFoundProblem()
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(UpdateRegularSeries))
                .WithSummary("Update a series");

            regularSeries.MapDelete("/{id}", RemoveRegularSeries)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveRegularSeries))
                .WithSummary("Remove a regular series from the list");

            regularSeries.MapPost("/{id}/convert-to-limited-series", ConvertToLimitedSeries)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .ProducesProblem(() => new CannotConvertToLimitedSeriesException(Id.Create<RegularSeries>()))
                .WithName(nameof(ConvertToLimitedSeries))
                .WithSummary("Convert a regular series to a limited series");

            regularSeries.MapPut("/{id}/tmdb-id", UpdateRegularSeriesTmdbId)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(UpdateRegularSeriesTmdbId))
                .WithSummary("Update a regular series TMDB ID");

            regularSeries.MapGet("/{id}/poster", GetRegularSeriesPoster)
                .ProducesPosterContentTypes()
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesRegularSeriesPosterNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetRegularSeriesPoster))
                .WithSummary("Get a poster for a regular series");

            regularSeries.MapPut("/{id}/poster", SetRegularSeriesPoster)
                .AcceptsPosterContentTypes()
                .ProducesPosterProblems()
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetRegularSeriesPoster))
                .WithSummary("Set a poster for a regular series");

            regularSeries.MapPut("/{id}/poster", SetIndirectRegularSeriesPoster)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetIndirectRegularSeriesPoster))
                .WithSummary("Set a poster for a regular series");

            regularSeries.MapDelete("/{id}/poster", RemoveRegularSeriesPoster)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveRegularSeriesPoster))
                .WithSummary("Remove a poster for a regular series");

            regularSeries.MapGet("/{seriesId}/seasons/periods/{periodId}/poster", GetSeasonPoster)
                .ProducesPosterContentTypes()
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSeasonPartNotFoundProblem()
                .ProducesSeasonPosterNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetSeasonPoster))
                .WithSummary("Get a poster for a season");

            regularSeries.MapPut("/{seriesId}/seasons/periods/{periodId}/poster", SetSeasonPoster)
                .AcceptsPosterContentTypes()
                .ProducesPosterProblems()
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSeasonPartNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetSeasonPoster))
                .WithSummary("Set a poster for a season");

            regularSeries.MapPut("/{seriesId}/seasons/periods/{periodId}/poster", SetIndirectSeasonPoster)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSeasonPartNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetIndirectSeasonPoster))
                .WithSummary("Set a poster for a season");

            regularSeries.MapDelete("/{seriesId}/seasons/periods/{periodId}/poster", RemoveSeasonPoster)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSeasonPartNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveSeasonPoster))
                .WithSummary("Remove a poster for a season");

            regularSeries.MapGet("/{seriesId}/special-episodes/{episodeId}/poster", GetSpecialEpisodePoster)
                .ProducesPosterContentTypes()
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSpecialEpisodeNotFoundProblem()
                .ProducesSpecialEpisodePosterNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetSpecialEpisodePoster))
                .WithSummary("Get a poster for a special episode");

            regularSeries.MapPut("/{seriesId}/special-episodes/{episodeId}/poster", SetSpecialEpisodePoster)
                .AcceptsPosterContentTypes()
                .ProducesPosterProblems()
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSpecialEpisodeNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetSpecialEpisodePoster))
                .WithSummary("Set a poster for a special episode");

            regularSeries.MapPut("/{seriesId}/special-episodes/{episodeId}/poster", SetIndirectSpecialEpisodePoster)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSpecialEpisodeNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetIndirectSpecialEpisodePoster))
                .WithSummary("Set a poster for a special episode");

            regularSeries.MapDelete("/{seriesId}/special-episodes/{episodeId}/poster", RemoveSpecialEpisodePoster)
                .ProducesRegularSeriesNotFoundProblem()
                .ProducesSpecialEpisodeNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveSpecialEpisodePoster))
                .WithSummary("Remove a poster for a special episode");

            return regularSeries;
        }
    }

    public static async Task<Ok<RegularSeriesModel>> GetRegularSeries(
        Guid id,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await regularSeriesService.GetRegularSeries(
            principal.ListId, Id.For<RegularSeries>(id), token));

    public static async Task<Created<RegularSeriesModel>> AddRegularSeries(
        RegularSeriesRequest request,
        RegularSeriesService regularSeriesService,
        LinkGenerator linkGenerator,
        HttpContext httpContext,
        CancellationToken token)
    {
        var series = await regularSeriesService.AddRegularSeries(httpContext.User.ListId, request.Validated(), token);
        var uri = linkGenerator.GetUriByName(httpContext, nameof(GetRegularSeries), new { id = series.Id });
        return TypedResults.Created(uri, series);
    }

    public static async Task<Ok<RegularSeriesModel>> UpdateRegularSeries(
        Guid id,
        RegularSeriesRequest request,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await regularSeriesService.UpdateRegularSeries(
            principal.ListId, Id.For<RegularSeries>(id), request.Validated(), token));

    public static async Task<NoContent> RemoveRegularSeries(
        Guid id,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await regularSeriesService.RemoveRegularSeries(principal.ListId, Id.For<RegularSeries>(id), token);
        return TypedResults.NoContent();
    }

    public static async Task<Ok<LimitedSeriesModel>> ConvertToLimitedSeries(
        Guid id,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await regularSeriesService.ConvertToLimitedSeries(
            principal.ListId, Id.For<RegularSeries>(id), token));

    public static async Task<Ok<RegularSeriesModel>> UpdateRegularSeriesTmdbId(
        Guid id,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token) =>
        TypedResults.Ok(await regularSeriesService.UpdateRegularSeriesTmdbRating(
            principal.ListId, Id.For<RegularSeries>(id), token));

    public static async Task<FileContentHttpResult> GetRegularSeriesPoster(
        Guid id,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var poster = await regularSeriesService.GetRegularSeriesPoster(
            principal.ListId, Id.For<RegularSeries>(id), token);

        return TypedResults.File(poster.Data, poster.Type);
    }

    public static async Task<Created> SetRegularSeriesPoster(
        Guid id,
        IFormFile file,
        RegularSeriesService regularSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var seriesId = Id.For<RegularSeries>(id);
        var content = new StreamableContent(file.OpenReadStream, file.Length, file.ContentType);

        var posterHash = await regularSeriesService.SetRegularSeriesPoster(principal.ListId, seriesId, content, token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(seriesId, posterHash));
    }

    public static async Task<Created> SetIndirectRegularSeriesPoster(
        Guid id,
        PosterUrlRequest request,
        RegularSeriesService regularSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var seriesId = Id.For<RegularSeries>(id);

        var posterHash = await regularSeriesService.SetRegularSeriesPoster(
            principal.ListId, seriesId, request.Validated(), token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(seriesId, posterHash));
    }

    public static async Task<NoContent> RemoveRegularSeriesPoster(
        Guid id,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await regularSeriesService.RemoveRegularSeriesPoster(principal.ListId, Id.For<RegularSeries>(id), token);
        return TypedResults.NoContent();
    }

    public static async Task<FileContentHttpResult> GetSeasonPoster(
        Guid seriesId,
        Guid periodId,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var poster = await regularSeriesService.GetSeasonPoster(
            principal.ListId, Id.For<RegularSeries>(seriesId), Id.For<SeasonPart>(periodId), token);

        return TypedResults.File(poster.Data, poster.Type);
    }

    public static async Task<Created> SetSeasonPoster(
        Guid seriesId,
        Guid periodId,
        IFormFile file,
        RegularSeriesService regularSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var typedSeriesId = Id.For<RegularSeries>(seriesId);
        var typedPeriodId = Id.For<SeasonPart>(periodId);

        var content = new StreamableContent(file.OpenReadStream, file.Length, file.ContentType);

        var posterHash = await regularSeriesService.SetSeasonPoster(
            principal.ListId, typedSeriesId, typedPeriodId, content, token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(typedSeriesId, typedPeriodId, posterHash));
    }

    public static async Task<Created> SetIndirectSeasonPoster(
        Guid seriesId,
        Guid periodId,
        PosterUrlRequest request,
        RegularSeriesService regularSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var typedSeriesId = Id.For<RegularSeries>(seriesId);
        var typedPeriodId = Id.For<SeasonPart>(periodId);

        var posterHash = await regularSeriesService.SetSeasonPoster(
            principal.ListId, typedSeriesId, typedPeriodId, request.Validated(), token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(typedSeriesId, typedPeriodId, posterHash));
    }

    public static async Task<NoContent> RemoveSeasonPoster(
        Guid seriesId,
        Guid periodId,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await regularSeriesService.RemoveSeasonPoster(
            principal.ListId, Id.For<RegularSeries>(seriesId), Id.For<SeasonPart>(periodId), token);

        return TypedResults.NoContent();
    }

    public static async Task<FileContentHttpResult> GetSpecialEpisodePoster(
        Guid seriesId,
        Guid episodeId,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var poster = await regularSeriesService.GetSpecialEpisodePoster(
            principal.ListId, Id.For<RegularSeries>(seriesId), Id.For<SpecialEpisode>(episodeId), token);

        return TypedResults.File(poster.Data, poster.Type);
    }

    public static async Task<Created> SetSpecialEpisodePoster(
        Guid seriesId,
        Guid episodeId,
        IFormFile file,
        RegularSeriesService regularSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var typedSeriesId = Id.For<RegularSeries>(seriesId);
        var typedEpisodeId = Id.For<SpecialEpisode>(episodeId);
        var content = new StreamableContent(file.OpenReadStream, file.Length, file.ContentType);

        var posterHash = await regularSeriesService.SetSpecialEpisodePoster(
            principal.ListId, typedSeriesId, typedEpisodeId, content, token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(typedSeriesId, typedEpisodeId, posterHash));
    }

    public static async Task<Created> SetIndirectSpecialEpisodePoster(
        Guid seriesId,
        Guid episodeId,
        PosterUrlRequest request,
        RegularSeriesService regularSeriesService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var typedSeriesId = Id.For<RegularSeries>(seriesId);
        var typedEpisodeId = Id.For<SpecialEpisode>(episodeId);

        var posterHash = await regularSeriesService.SetSpecialEpisodePoster(
            principal.ListId, typedSeriesId, typedEpisodeId, request.Validated(), token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(typedSeriesId, typedEpisodeId, posterHash));
    }

    public static async Task<NoContent> RemoveSpecialEpisodePoster(
        Guid seriesId,
        Guid episodeId,
        RegularSeriesService regularSeriesService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await regularSeriesService.RemoveSpecialEpisodePoster(
            principal.ListId, Id.For<RegularSeries>(seriesId), Id.For<SpecialEpisode>(episodeId), token);

        return TypedResults.NoContent();
    }
}
