using System.ComponentModel.DataAnnotations;

using Cineaste.Application.Movies;
using Cineaste.Application.Posters;
using Cineaste.Posters;
using Cineaste.Shared.Models.External;

namespace Cineaste.Endpoints;

public static class MovieEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointConventionBuilder MapMovieEndpoints()
        {
            var movies = endpoints.MapGroup("/movies")
                .RequireAuthorization()
                .WithTags("Movies");

            movies.MapGet("/{id}", GetMovie)
                .ProducesMovieNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetMovie))
                .WithSummary("Get a movie");

            movies.MapPost("/", AddMovie)
                .ProducesMovieRequestValidationProblem()
                .ProducesMovieKindNotFoundProblem()
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(AddMovie))
                .WithSummary("Add a movie to the list");
            
            movies.MapPut("/{id}", UpdateMovie)
                .ProducesMovieRequestValidationProblem()
                .ProducesMovieNotFoundProblem()
                .ProducesMovieKindNotFoundProblem()
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(UpdateMovie))
                .WithSummary("Update a movie");

            movies.MapDelete("/{id}", RemoveMovie)
                .ProducesMovieNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveMovie))
                .WithSummary("Remove a movie from the list");

            movies.MapPost("/tmdb/import", ImportMovieFromTmdb)
                .ProducesMovieNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(ImportMovieFromTmdb))
                .WithSummary("Import a movie from TMDB");

            movies.MapPost("/{id}/tmdb/update-rating", UpdateMovieTmdbRating)
                .ProducesMovieNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(UpdateMovieTmdbRating))
                .WithSummary("Update a movie TMDB rating");

            movies.MapGet("/{id}/poster", GetMoviePoster)
                .ProducesPosterContentTypes()
                .ProducesMovieNotFoundProblem()
                .ProducesMoviePosterNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetMoviePoster))
                .WithSummary("Get a poster for a movie");

            movies.MapPut("/{id}/poster/file", SetMoviePosterFromFile)
                .AcceptsMultipartFormData()
                .ProducesPosterProblems()
                .ProducesMovieNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetMoviePosterFromFile))
                .WithSummary("Set a poster for a movie from a file");

            movies.MapPut("/{id}/poster/url", SetMoviePosterFromUrl)
                .ProducesMovieNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetMoviePosterFromUrl))
                .WithSummary("Set a poster for a movie from a URL");

            movies.MapDelete("/{id}/poster", RemoveMoviePoster)
                .ProducesMovieNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveMoviePoster))
                .WithSummary("Remove a poster for a movie");

            return movies;
        }
    }

    public static async Task<Ok<MovieModel>> GetMovie(
        Guid id,
        MovieService movieService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var movie = await movieService.GetMovie(principal.ListId, Id.For<Movie>(id), token);
        return TypedResults.Ok(movie.ToMovieModel(posterUrlProvider));
    }

    public static async Task<Created<MovieModel>> AddMovie(
        MovieRequest request,
        MovieService movieService,
        IPosterUrlProvider posterUrlProvider,
        LinkGenerator linkGenerator,
        HttpContext httpContext,
        CancellationToken token)
    {
        var movie = await movieService.AddMovie(httpContext.User.ListId, request.Validated(), token);

        var uri = linkGenerator.GetUriByName(httpContext, nameof(GetMovie), new { id = movie.Id });
        var movieModel = movie.ToMovieModel(posterUrlProvider);

        return TypedResults.Created(uri, movieModel);
    }

    public static async Task<Ok<MovieModel>> UpdateMovie(
        Guid id,
        MovieRequest request,
        MovieService movieService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var movie = await movieService.UpdateMovie(principal.ListId, Id.For<Movie>(id), request.Validated(), token);
        return TypedResults.Ok(movie.ToMovieModel(posterUrlProvider));
    }

    public static async Task<NoContent> RemoveMovie(
        Guid id,
        MovieService movieService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await movieService.RemoveMovie(principal.ListId, Id.For<Movie>(id), token);
        return TypedResults.NoContent();
    }

    public static async Task<Ok<MovieModel>> ImportMovieFromTmdb(
        TmdbImportRequest request,
        MovieService movieService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var movie = await movieService.ImportMovieFromTmdb(principal.ListId, request.Validated(), token);
        return TypedResults.Ok(movie.ToMovieModel(posterUrlProvider));
    }

    public static async Task<Ok<MovieModel>> UpdateMovieTmdbRating(
        Guid id,
        MovieService movieService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var movie = await movieService.UpdateMovieTmdbRating(principal.ListId, Id.For<Movie>(id), token);
        return TypedResults.Ok(movie.ToMovieModel(posterUrlProvider));
    }

    public static async Task<FileContentHttpResult> GetMoviePoster(
        Guid id,
        MovieService movieService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var poster = await movieService.GetMoviePoster(principal.ListId, Id.For<Movie>(id), token);
        return TypedResults.File(poster.Data, poster.ContentType);
    }

    public static async Task<Created> SetMoviePosterFromFile(
        Guid id,
        [Required, Poster] IFormFile file,
        MovieService movieService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var movieId = Id.For<Movie>(id);
        var content = new StreamableContent(file.OpenReadStream, file.Length, file.ContentType);

        var posterHash = await movieService.SetMoviePoster(principal.ListId, movieId, content, token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(movieId, posterHash));
    }

    public static async Task<Created> SetMoviePosterFromUrl(
        Guid id,
        PosterUrlRequest request,
        MovieService movieService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var movieId = Id.For<Movie>(id);

        var posterHash = await movieService.SetMoviePoster(principal.ListId, movieId, request.Validated(), token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(movieId, posterHash));
    }

    public static async Task<NoContent> RemoveMoviePoster(
        Guid id,
        MovieService movieService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await movieService.RemoveMoviePoster(principal.ListId, Id.For<Movie>(id), token);
        return TypedResults.NoContent();
    }
}
