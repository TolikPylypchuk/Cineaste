using Cineaste.Application.Services.Tmdb;
using Cineaste.Shared.Models.Integration;

namespace Cineaste.Endpoints;

public static class IntegrationEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointConventionBuilder MapIntegrationEndpoints()
        {
            var integration = endpoints.MapGroup("/integration")
                .WithTags("Integration");

            var tmdb = integration.MapGroup("/tmdb")
                .WithTags("TMDB");

            tmdb.MapGet("/is-available", CheckTmdbAvailability)
                .WithName(nameof(CheckTmdbAvailability))
                .WithSummary("Check whether TMDB integration is available");

            return integration;
        }
    }

    public static Ok<TmdbAvailabilityModel> CheckTmdbAvailability(ITmdbDataProvider tmdbDataProvider) =>
        TypedResults.Ok(new TmdbAvailabilityModel(tmdbDataProvider.IsAvailable));
}
