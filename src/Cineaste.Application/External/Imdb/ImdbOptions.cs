namespace Cineaste.Application.External.Imdb;

internal sealed record ImdbOptions
{
    public required string RatingsDataEndpoint { get; init; }
}
