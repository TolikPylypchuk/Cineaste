namespace Cineaste.Application.Services.Tmdb;

internal sealed record TmdbOptions
{
    public required string ApiKey { get; init; }
    public required int CacheExpirationSeconds { get; init; }
}
