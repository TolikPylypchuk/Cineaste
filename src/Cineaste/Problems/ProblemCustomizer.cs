using Cineaste.Application.Base;
using Cineaste.Application.External.Tmdb;
using Cineaste.Application.Franchises;
using Cineaste.Application.Kinds;
using Cineaste.Application.Lists;
using Cineaste.Application.Movies;
using Cineaste.Application.Posters;
using Cineaste.Application.Series;

using Microsoft.AspNetCore.WebUtilities;

using static Microsoft.AspNetCore.Http.StatusCodes;

namespace Cineaste.Problems;

internal class ProblemCustomizer(IHostEnvironment env)
{
    public void CustomizeProblemDetails(ProblemDetails problemDetails, Exception exception, string? endpoint)
    {
        switch (exception)
        {
            case ValidationException ex:
                problemDetails.Type = this.CreateProblemType(Types.Validation);
                problemDetails.Title = "Validation has failed";
                problemDetails.Status = Status400BadRequest;
                problemDetails.Extensions[Props.Errors] = ex.Errors
                    .GroupBy(error => error.PropertyName, error => error.ErrorCode)
                    .ToDictionary(errors => errors.Key, errors => errors.ToList());
                break;
            case PosterException ex:
                this.CustomizeProblemDetails(problemDetails, ex);
                break;
            case NotFoundException ex:
                this.CustomizeProblemDetails(problemDetails, ex);
                break;
            case NotImplementedException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotImplemented);
                problemDetails.Title = "Not implemented";
                problemDetails.Status = Status501NotImplemented;
                break;
            case ListIdClaimMissingException ex:
                problemDetails.Type = this.CreateProblemType(Types.Claim, Types.ListId, Types.Missing);
                problemDetails.Title = "List id claim is missing";
                problemDetails.Status = Status400BadRequest;
                break;
            case ListIdClaimInvalidException ex:
                problemDetails.Type = this.CreateProblemType(Types.Claim, Types.ListId, Types.Invalid);
                problemDetails.Title = "List id claim is invalid";
                problemDetails.Status = Status400BadRequest;
                break;
            case CannotConvertToLimitedSeriesException ex:
                problemDetails.Type = this.CreateProblemType(
                    Types.RegularSeries, Types.Conversion, Types.LimitedSeries);
                problemDetails.Title = "Cannot convert a series to a limited series";
                problemDetails.Status = Status400BadRequest;
                problemDetails.Extensions[Props.RegularSeriesId] = ex.RegularSeriesId;
                break;
            case MovieKindsUsedException ex:
                problemDetails.Type = this.CreateProblemType(Types.Movie, Types.Kind, Types.Used);
                problemDetails.Title = "Movie kind is used and cannot be deleted";
                problemDetails.Status = Status400BadRequest;
                problemDetails.Extensions[Props.KindIds] = ex.KindIds;
                break;
            case SeriesKindsUsedException ex:
                problemDetails.Type = this.CreateProblemType(Types.RegularSeries, Types.Kind, Types.Used);
                problemDetails.Title = "Series kind is used and cannot be deleted";
                problemDetails.Status = Status400BadRequest;
                problemDetails.Extensions[Props.KindIds] = ex.KindIds;
                break;
            case TmdbIntegrationNotConfiguredException ex:
                problemDetails.Type = this.CreateProblemType(Types.Integration, Types.Tmdb, Types.NotConfigured);
                problemDetails.Title = "The TMDB integration is not configured";
                problemDetails.Status = Status501NotImplemented;
                break;
            default:
                this.CustomizeDefaultProblemDetails(problemDetails);
                break;
        }

        if (env.IsDevelopment())
        {
            problemDetails.Extensions.Add(Props.ExceptionDetails, new ExceptionDetails(exception));
        }

        int status = problemDetails.Status ?? Status500InternalServerError;
        problemDetails.Title ??= ReasonPhrases.GetReasonPhrase(status);

        problemDetails.Detail ??= exception.Message;
        problemDetails.Instance ??= endpoint;
    }

    private void CustomizeProblemDetails(ProblemDetails problemDetails, PosterException exception)
    {
        switch (exception)
        {
            case PosterFetchException:
                problemDetails.Type = this.CreateProblemType(Types.Poster);
                problemDetails.Title = "Poster fetch error";
                problemDetails.Status = Status503ServiceUnavailable;
                break;
            case PosterFetchResponseException ex:
                problemDetails.Type = this.CreateProblemType(Types.Poster, Types.ErrorResponse);
                problemDetails.Title = "Unsuccessful response when fetching a poster";
                problemDetails.Status = Status503ServiceUnavailable;
                problemDetails.Extensions[Props.Response] = ex.Response;
                problemDetails.Extensions[Props.Url] = ex.Url;
                break;
            case UnsupportedPosterTypeException ex:
                problemDetails.Type = this.CreateProblemType(Types.Poster, Types.Type, Types.Unsupported);
                problemDetails.Title = "Unsupported poster type";
                problemDetails.Status = Status415UnsupportedMediaType;
                problemDetails.Extensions[Props.ContentType] = ex.ContentType;
                problemDetails.Extensions[Props.Url] = ex.Url;
                break;
            case NoPosterContentTypeException ex:
                problemDetails.Type = this.CreateProblemType(Types.Poster, Types.Type, Types.Missing);
                problemDetails.Title = "Missing poster content type";
                problemDetails.Status = Status503ServiceUnavailable;
                problemDetails.Extensions[Props.Url] = ex.Url;
                break;
            case NoPosterContentLengthException ex:
                problemDetails.Type = this.CreateProblemType(Types.Poster, Types.Length, Types.Missing);
                problemDetails.Title = "Missing poster content length";
                problemDetails.Status = Status503ServiceUnavailable;
                problemDetails.Extensions[Props.Url] = ex.Url;
                break;
            default:
                this.CustomizeDefaultProblemDetails(problemDetails);
                break;
        }
    }

    private void CustomizeProblemDetails(ProblemDetails problemDetails, NotFoundException exception)
    {
        switch (exception)
        {
            case ListNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.List);
                problemDetails.Title = "List not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.ListId;
                break;
            case ListItemNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.ListItem);
                problemDetails.Title = "List item not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.ItemId;
                break;
            case MovieNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Movie);
                problemDetails.Title = "Movie not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.MovieId;
                break;
            case TmdbMovieNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Tmdb, Types.Movie);
                problemDetails.Title = "Movie not found in TMDB";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.TmdbId;
                break;
            case MovieKindNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.MovieKind);
                problemDetails.Title = "Movie kind not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.KindId;
                break;
            case MoviePosterNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Poster, Types.Movie);
                problemDetails.Title = "Movie poster not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.MovieId] = ex.MovieId;
                break;
            case RegularSeriesNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.RegularSeries);
                problemDetails.Title = "Series not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.RegularSeriesId;
                break;
            case RegularSeriesPosterNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Poster, Types.RegularSeries);
                problemDetails.Title = "Series poster not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.RegularSeriesId] = ex.RegularSeriesId;
                break;
            case SeasonPartNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.RegularSeries, Types.SeasonPart);
                problemDetails.Title = "Series period not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.PartId;
                break;
            case SeasonPosterNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Poster, Types.Season);
                problemDetails.Title = "Season poster not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.PartId] = ex.PartId;
                break;
            case SpecialEpisodeNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.RegularSeries, Types.SpecialEpisode);
                problemDetails.Title = "Special episode not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.EpisodeId;
                break;
            case SpecialEpisodePosterNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Poster, Types.SpecialEpisode);
                problemDetails.Title = "Special episode poster not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.EpisodeId] = ex.EpisodeId;
                break;
            case LimitedSeriesNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.LimitedSeries);
                problemDetails.Title = "Limited series not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.LimitedSeriesId;
                break;
            case LimitedSeriesPosterNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Poster, Types.LimitedSeries);
                problemDetails.Title = "Limited series poster not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.LimitedSeriesId] = ex.LimitedSeriesId;
                break;
            case SeriesKindNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.SeriesKind);
                problemDetails.Title = "Series kind not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.KindId;
                break;
            case FranchiseNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Franchise);
                problemDetails.Title = "Franchise not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.FranchiseId;
                break;
            case FranchiseItemNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.FranchiseItem);
                problemDetails.Title = "Franchise item not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.Id] = ex.ItemId;
                problemDetails.Extensions[Props.ItemType] = ex.ItemType;
                break;
            case FranchiseItemWithNumberNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.FranchiseItem);
                problemDetails.Title = "Franchise item not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.FranchiseId] = ex.FranchiseId;
                problemDetails.Extensions[Props.SequenceNumber] = ex.SequenceNumber;
                break;
            case FranchiseItemsNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.FranchiseItems);
                problemDetails.Title = "Franchise items not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.MovieIds] = ex.MovieIds;
                problemDetails.Extensions[Props.RegularSeriesIds] = ex.RegularSeriesIds;
                problemDetails.Extensions[Props.LimitedSeriesIds] = ex.LimitedSeriesIds;
                problemDetails.Extensions[Props.FranchiseIds] = ex.FranchiseIds;
                break;
            case FranchisePosterNotFoundException ex:
                problemDetails.Type = this.CreateProblemType(Types.NotFound, Types.Poster, Types.Franchise);
                problemDetails.Title = "Franchise poster not found";
                problemDetails.Status = Status404NotFound;
                problemDetails.Extensions[Props.FranchiseId] = ex.FranchiseId;
                break;
            default:
                this.CustomizeDefaultProblemDetails(problemDetails);
                break;
        }
    }

    private void CustomizeDefaultProblemDetails(ProblemDetails problemDetails)
    {
        problemDetails.Type = this.CreateProblemType(Types.Unhandled);
        problemDetails.Title = "Unhandled problem";
    }

    private string CreateProblemType(params ReadOnlySpan<string> types) =>
        $"/problem/{String.Join('/', types)}";
}

file static class Types
{
    public const string Claim = "claim";
    public const string Conversion = "conversion";

    public const string ErrorResponse = "error-response";

    public const string Franchise = "franchise";
    public const string FranchiseItem = "franchise-item";
    public const string FranchiseItems = "franchise-items";

    public const string Integration = "integration";
    public const string Invalid = "invalid";

    public const string Kind = "kind";

    public const string Length = "length";
    public const string LimitedSeries = "limited-series";
    public const string List = "list";
    public const string ListId = "list-id";
    public const string ListItem = "list-item";

    public const string Missing = "missing";
    public const string Movie = "movie";
    public const string MovieKind = "movie-kind";

    public const string NotConfigured = "not-configured";
    public const string NotFound = "not-found";
    public const string NotImplemented = "not-implemented";

    public const string Poster = "poster";

    public const string RegularSeries = "regular-series";

    public const string Season = "season";
    public const string SeasonPart = "season-part";
    public const string SeriesKind = "series-kind";
    public const string SpecialEpisode = "special-episode";

    public const string Tmdb = "tmdb";
    public const string Type = "type";

    public const string Unhandled = "unhandled";
    public const string Unsupported = "unsupported";
    public const string Used = "used";

    public const string Validation = "validation";
}

file static class Props
{
    public const string ContentType = "contentType";

    public const string EpisodeId = "episodeId";
    public const string Errors = "errors";
    public const string ExceptionDetails = "exceptionDetails";

    public const string FranchiseId = "franchiseId";
    public const string FranchiseIds = "franchiseIds";

    public const string Id = "id";
    public const string ItemType = "itemType";

    public const string KindIds = "kindIds";

    public const string LimitedSeriesId = "limitedSeriesId";
    public const string LimitedSeriesIds = "limitedSeriesIds";

    public const string MovieId = "movieId";
    public const string MovieIds = "movieIds";

    public const string PartId = "partId";

    public const string RegularSeriesId = "regularSeriesId";
    public const string RegularSeriesIds = "regularSeriesIds";
    public const string Response = "response";

    public const string SequenceNumber = "sequenceNumber";

    public const string Url = "url";
}
