namespace Cineaste.Application.Series;

public sealed class CannotConvertToLimitedSeriesException(
    Id<RegularSeries> regularSeriesId,
    Exception? innerException = null)
    : Exception($"Cannot convert regular series {regularSeriesId} to a limited series", innerException)
{
    public Id<RegularSeries> RegularSeriesId { get; } = regularSeriesId;
}
