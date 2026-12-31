using System.Text.Json.Serialization;

using Cineaste.Shared.Json;
using Cineaste.Shared.Models.External;

namespace Cineaste.Client.Api;

public interface IIntegrationApi
{
    [Get("/integration/tmdb/is-available")]
    Task<IApiResponse<TmdbAvailabilityModel>> CheckTmdbAvailability();
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(ImmutableValueListConverterFactory)])]
[JsonSerializable(typeof(TmdbAvailabilityModel))]
public sealed partial class IntegrationApiContext : JsonSerializerContext;
