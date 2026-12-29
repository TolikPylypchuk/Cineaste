using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Cineaste.Persistence.Converters.External;

internal sealed class ImdbRatingConverter : ValueConverter<ImdbRating, decimal>
{
    public ImdbRatingConverter()
        : base(id => id.Value, id => new ImdbRating(id))
    { }
}
