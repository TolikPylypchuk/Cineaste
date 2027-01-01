using System.ComponentModel.DataAnnotations;

using Cineaste.Application.Franchises;
using Cineaste.Application.Posters;
using Cineaste.Posters;

namespace Cineaste.Endpoints;

public static class FranchiseEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointConventionBuilder MapFranchiseEndpoints()
        {
            var franchises = endpoints.MapGroup("/franchises")
                .RequireAuthorization()
                .WithTags("Franchises");

            franchises.MapGet("/{id}", GetFranchise)
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetFranchise))
                .WithSummary("Get a franchise");

            franchises.MapPost("/", AddFranchise)
                .ProducesFranchiseRequestValidationProblem()
                .ProducesFranchiseNotFoundProblem()
                .ProducesFranchiseItemsNotFoundProblem()
                .ProducesMovieKindNotFoundProblem()
                .ProducesSeriesKindNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(AddFranchise))
                .WithSummary("Add a franchise to the list");

            franchises.MapPut("/{id}", UpdateFranchise)
                .ProducesFranchiseRequestValidationProblem()
                .ProducesFranchiseNotFoundProblem()
                .ProducesFranchiseItemsNotFoundProblem()
                .ProducesMovieKindNotFoundProblem()
                .ProducesSeriesKindNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(UpdateFranchise))
                .WithSummary("Update a franchise");

            franchises.MapDelete("/{id}", RemoveFranchise)
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveFranchise))
                .WithSummary("Remove a franchise from the list");

            franchises.MapGet("/{id}/poster", GetFranchisePoster)
                .ProducesPosterContentTypes()
                .ProducesFranchiseNotFoundProblem()
                .ProducesFranchisePosterNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(GetFranchisePoster))
                .WithSummary("Get a poster for a franchise");

            franchises.MapPut("/{id}/poster/file", SetFranchisePosterFromFile)
                .AcceptsMultipartFormData()
                .ProducesPosterProblems()
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetFranchisePosterFromFile))
                .WithSummary("Set a poster for a franchise from a file");

            franchises.MapPut("/{id}/poster/url", SetFranchisePosterFromUrl)
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(SetFranchisePosterFromUrl))
                .WithSummary("Set a poster for a franchise from a URL");

            franchises.MapDelete("/{id}/poster", RemoveFranchisePoster)
                .ProducesFranchiseNotFoundProblem()
                .ProducesListNotFoundProblem()
                .WithName(nameof(RemoveFranchisePoster))
                .WithSummary("Remove a poster for a franchise");

            return franchises;
        }
    }

    private static async Task<Ok<FranchiseModel>> GetFranchise(
        Guid id,
        FranchiseService franchiseService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var franchise = await franchiseService.GetFranchise(principal.ListId, Id.For<Franchise>(id), token);
        return TypedResults.Ok(franchise.ToFranchiseModel(posterUrlProvider));
    }

    private static async Task<Created<FranchiseModel>> AddFranchise(
        FranchiseRequest request,
        FranchiseService franchiseService,
        IPosterUrlProvider posterUrlProvider,
        LinkGenerator linkGenerator,
        HttpContext httpContext,
        CancellationToken token)
    {
        var franchise = await franchiseService.AddFranchise(httpContext.User.ListId, request.Validated(), token);

        var uri = linkGenerator.GetUriByName(httpContext, nameof(GetFranchise), new { id = franchise.Id });
        var franchiseModel = franchise.ToFranchiseModel(posterUrlProvider);

        return TypedResults.Created(uri, franchiseModel);
    }

    private static async Task<Ok<FranchiseModel>> UpdateFranchise(
        Guid id,
        FranchiseRequest request,
        FranchiseService franchiseService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var franchise = await franchiseService.UpdateFranchise(
            principal.ListId, Id.For<Franchise>(id), request.Validated(), token);

        return TypedResults.Ok(franchise.ToFranchiseModel(posterUrlProvider));
    }

    private static async Task<NoContent> RemoveFranchise(
        Guid id,
        FranchiseService franchiseService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await franchiseService.RemoveFranchise(principal.ListId, Id.For<Franchise>(id), token);
        return TypedResults.NoContent();
    }

    private static async Task<FileContentHttpResult> GetFranchisePoster(
        Guid id,
        FranchiseService franchiseService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var poster = await franchiseService.GetFranchisePoster(principal.ListId, Id.For<Franchise>(id), token);
        return TypedResults.File(poster.Data, poster.ContentType);
    }

    private static async Task<Created> SetFranchisePosterFromFile(
        Guid id,
        [Required, Poster] IFormFile file,
        FranchiseService franchiseService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var franchiseId = Id.For<Franchise>(id);
        var content = new StreamableContent(file.OpenReadStream, file.Length, file.ContentType);

        var posterHash = await franchiseService.SetFranchisePoster(principal.ListId, franchiseId, content, token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(franchiseId, posterHash));
    }

    private static async Task<Created> SetFranchisePosterFromUrl(
        Guid id,
        PosterUrlRequest request,
        FranchiseService franchiseService,
        IPosterUrlProvider posterUrlProvider,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        var franchiseId = Id.For<Franchise>(id);

        var posterHash = await franchiseService.SetFranchisePoster(
            principal.ListId, franchiseId, request.Validated(), token);

        return TypedResults.Created(posterUrlProvider.GetPosterUrl(franchiseId, posterHash));
    }

    private static async Task<NoContent> RemoveFranchisePoster(
        Guid id,
        FranchiseService franchiseService,
        ClaimsPrincipal principal,
        CancellationToken token)
    {
        await franchiseService.RemoveFranchisePoster(principal.ListId, Id.For<Franchise>(id), token);
        return TypedResults.NoContent();
    }
}
