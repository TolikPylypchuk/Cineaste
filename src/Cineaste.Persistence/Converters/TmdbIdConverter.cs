using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Cineaste.Persistence.Converters;

internal sealed class TmdbIdConverter : ValueConverter<TmdbId, long>
{
    public TmdbIdConverter()
        : base(id => id.Value, id => new TmdbId(id))
    { }
}
