namespace Cineaste.Application.Exceptions;

public sealed record OriginalResponseDetails(
    int StatusCode,
    ImmutableDictionary<string, object> Headers,
    string Body);
