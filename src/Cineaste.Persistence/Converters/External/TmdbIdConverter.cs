using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Cineaste.Persistence.Converters.External;

internal sealed class TmdbIdConverter : ValueConverter<TmdbId, int>
{
    public TmdbIdConverter()
        : base(id => id.Value, id => new TmdbId(id))
    { }
}
