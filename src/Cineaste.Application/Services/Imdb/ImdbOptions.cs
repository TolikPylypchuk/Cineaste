namespace Cineaste.Application.Services.Imdb;

internal sealed record ImdbOptions
{
    public required string RatingsDataEndpoint { get; init; }
}
