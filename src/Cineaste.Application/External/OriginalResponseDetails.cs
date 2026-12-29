namespace Cineaste.Application.External;

public sealed record OriginalResponseDetails(
    int StatusCode,
    ImmutableDictionary<string, object> Headers,
    string Body);
