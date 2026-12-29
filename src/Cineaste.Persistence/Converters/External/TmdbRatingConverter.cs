using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Cineaste.Persistence.Converters.External;

internal sealed class TmdbRatingConverter : ValueConverter<TmdbRating, decimal>
{
    public TmdbRatingConverter()
        : base(id => id.Value, id => new TmdbRating(id))
    { }
}
