using static Cineaste.Common.Constants;

namespace Cineaste.Shared.Validation.Series;

public sealed class SpecialEpisodeRequestValidator : TitledRequestValidator<SpecialEpisodeRequest>
{
    public SpecialEpisodeRequestValidator()
        : base("SpecialEpisode")
    {
        this.RuleFor(req => new { req.IsWatched, req.IsReleased })
            .Must(x => x.IsWatched.Implies(x.IsReleased))
            .WithErrorCode(this.ErrorCode(req => req.IsWatched, Invalid));

        this.RuleFor(req => new { req.IsReleased, req.Year, req.Month })
            .Must(x =>
            {
                var today = DateTime.Now;
                return (x.Year, x.Month) switch
                {
                    (int year, _) when year < today.Year => x.IsReleased,
                    (int year, _) when year > today.Year => !x.IsReleased,
                    (int year, int month) when year == today.Year && month < today.Month => x.IsReleased,
                    (int year, int month) when year == today.Year && month > today.Month => !x.IsReleased,
                    _ => true
                };
            })
            .WithErrorCode(this.ErrorCode(req => req.IsReleased, Invalid));

        this.RuleFor(req => req.Network)
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(req => req.Network, Empty))
            .MaximumLength(MaxNameLength)
            .WithErrorCode(this.ErrorCode(req => req.Network, TooLong));

        this.RuleFor(req => req.Month)
            .InclusiveBetween(1, 12)
            .WithErrorCode(this.ErrorCode(req => req.Month, Invalid));

        this.RuleFor(req => req.Year)
            .GreaterThan(MinYear)
            .WithErrorCode(this.ErrorCode(req => req.Year, TooLow));

        this.RuleFor(req => req.TmdbSeasonNumber)
            .Must(tmdbSeasonNum => !tmdbSeasonNum.HasValue || tmdbSeasonNum.Value >= 0)
            .WithErrorCode(this.ErrorCode(req => req.TmdbSeasonNumber, Invalid));

        this.RuleFor(req => new { req.TmdbSeasonNumber, req.TmdbEpisodeNumber })
            .Must(numbers => !numbers.TmdbEpisodeNumber.HasValue || numbers.TmdbSeasonNumber.HasValue)
            .WithErrorCode(this.ErrorCode(req => req.TmdbSeasonNumber, Null));

        this.RuleFor(req => req.TmdbEpisodeNumber)
            .Must(tmdbEpisodeNumber => !tmdbEpisodeNumber.HasValue || tmdbEpisodeNumber.Value > 0)
            .WithErrorCode(this.ErrorCode(req => req.TmdbEpisodeNumber, Invalid));

        this.RuleFor(req => new { req.TmdbSeasonNumber, req.TmdbEpisodeNumber })
            .Must(numbers => !numbers.TmdbSeasonNumber.HasValue || numbers.TmdbEpisodeNumber.HasValue)
            .WithErrorCode(this.ErrorCode(req => req.TmdbEpisodeNumber, Null));

        this.RuleFor(req => req.RottenTomatoesId)
            .Matches(RottenTomatoesIdRegex)
            .WithErrorCode(this.ErrorCode(req => req.RottenTomatoesId, Invalid));
    }
}
