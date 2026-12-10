using System.Text.Json.Serialization;

using Cineaste.Shared.Json;

namespace Cineaste.Client.Api;

public interface ICultureApi
{
    [Get("/cultures")]
    Task<IApiResponse<DataModel<SimpleCultureModel>>> GetAllCultures();
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, Converters = [typeof(ImmutableValueListConverterFactory)])]
[JsonSerializable(typeof(DataModel<SimpleCultureModel>))]
[JsonSerializable(typeof(ImmutableList<SimpleCultureModel>))]
[JsonSerializable(typeof(SimpleCultureModel))]
public sealed partial class CultureApiContext : JsonSerializerContext;
