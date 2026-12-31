using Cineaste.Shared.Models.Series;

using static Cineaste.Shared.TestData.TitleUtils;

namespace Cineaste.Shared.Validation.Series;

public class SpecialEpisodeRequestValidatorTests
{
    private static readonly string[] SingleEmptyString = [""];

    private readonly SpecialEpisodeRequestValidator validator = new();

    public static Arbitrary<int> ValidYear =>
        new ArbitraryValidYear();

    public static Arbitrary<byte> ValidMonth =>
        new ArbitraryValidMonth();

    [Fact(DisplayName = "Validator should validate that titles aren't empty")]
    public void ValidatorShouldValidateTitlesNotEmpty()
    {
        var result = validator.TestValidate(this.Request(titles: []));

        result.ShouldHaveValidationErrorFor(req => req.Titles)
            .WithErrorCode("SpecialEpisode.Titles.Empty");
    }

    [Property(DisplayName = "Validator should validate that titles have distinct names")]
    public void ValidatorShouldValidateTitlesDistinctNames(NonEmptyString title)
    {
        var result = validator.TestValidate(this.Request(titles: [title.Get, title.Get]));

        result.ShouldHaveValidationErrorFor(req => req.Titles)
            .WithErrorCode("SpecialEpisode.Titles.Distinct.Names");
    }

    [Property(DisplayName = "Validator should validate that titles have distinct sequence numbers")]
    public void ValidatorShouldValidateTitlesDistinctSequenceNumbers(NonEmptyString title1, NonEmptyString title2)
    {
        var result = validator.TestValidate(this.Request(
            titles: [title1.Get, title2.Get], differentTitleSequenceNumbers: false));

        result.ShouldHaveValidationErrorFor(req => req.Titles)
            .WithErrorCode("SpecialEpisode.Titles.Distinct.SequenceNumbers");
    }

    [Fact(DisplayName = "Validator should validate that original titles aren't empty")]
    public void ValidatorShouldValidateOriginalTitlesNotEmpty()
    {
        var result = validator.TestValidate(this.Request(originalTitles: []));

        result.ShouldHaveValidationErrorFor(req => req.OriginalTitles)
            .WithErrorCode("SpecialEpisode.OriginalTitles.Empty");
    }

    [Property(DisplayName = "Validator should validate that original titles have distinct names")]
    public void ValidatorShouldValidateOriginalTitlesDistinctNames(NonEmptyString title)
    {
        var result = validator.TestValidate(this.Request(originalTitles: [title.Get, title.Get]));

        result.ShouldHaveValidationErrorFor(req => req.OriginalTitles)
            .WithErrorCode("SpecialEpisode.OriginalTitles.Distinct.Names");
    }

    [Property(DisplayName = "Validator should validate that original titles have distinct sequence numbers")]
    public void ValidatorShouldValidateOriginalTitlesDistinctSequenceNumbers(
        NonEmptyString title1,
        NonEmptyString title2)
    {
        var result = validator.TestValidate(this.Request(
            originalTitles: [title1.Get, title2.Get], differentOriginalTitleSequenceNumbers: false));

        result.ShouldHaveValidationErrorFor(req => req.OriginalTitles)
            .WithErrorCode("SpecialEpisode.OriginalTitles.Distinct.SequenceNumbers");
    }

    [Fact(DisplayName = "Validator should validate titles")]
    public void ValidatorShouldValidateTitles()
    {
        var result = validator.TestValidate(this.Request(titles: SingleEmptyString));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Titles.Name.Empty");
    }

    [Fact(DisplayName = "Validator should validate original titles")]
    public void ValidatorShouldValidateOriginalTitles()
    {
        var result = validator.TestValidate(this.Request(originalTitles: SingleEmptyString));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("OriginalTitles.Name.Empty");
    }

    [Property(DisplayName = "Validator should validate correlation of watched and released")]
    public void ValidatorShouldValidateCorrelationOfWatchedAndReleased(bool isWatched, bool isReleased)
    {
        var result = validator.TestValidate(this.Request(isWatched: isWatched, isReleased: isReleased));

        if (isWatched && !isReleased)
        {
            result.ShouldHaveValidationErrors()
                .WithErrorCode("SpecialEpisode.IsWatched.Invalid");
        } else
        {
            result.ShouldNotHaveAnyValidationErrors();
        }
    }

    [Property(DisplayName = "Validator should validate network")]
    public void ValidatorShouldValidateNetwork(string network)
    {
        var result = validator.TestValidate(this.Request(network: network));

        if (String.IsNullOrWhiteSpace(network))
        {
            result.ShouldHaveValidationErrorFor(req => req.Network)
                .WithErrorCode("SpecialEpisode.Network.Empty");
        } else if (network.Length > MaxNameLength)
        {
            result.ShouldHaveValidationErrorFor(req => req.Network)
                .WithErrorCode("SpecialEpisode.Network.TooLong");
        } else
        {
            result.ShouldNotHaveValidationErrorFor(req => req.Network);
        }
    }

    [Property(
        DisplayName = "Validator should validate correlation of month/year and released",
        Arbitrary = new[] { typeof(SpecialEpisodeRequestValidatorTests) })]
    public void ValidatorShouldValidateCorrelationOfMonthYearAndReleased(byte month, int year, bool isReleased)
    {
        int thisYear = DateTime.Now.Year;
        int thisMonth = DateTime.Now.Month;

        var result = validator.TestValidate(this.Request(month: month, year: year, isReleased: isReleased));

        if (year < thisYear && !isReleased ||
            year == thisYear && month < thisMonth && !isReleased ||
            thisYear < year && isReleased ||
            year == thisYear && month > thisMonth && isReleased)
        {
            result.ShouldHaveValidationErrors()
                .WithErrorCode("SpecialEpisode.IsReleased.Invalid");
        } else
        {
            result.ShouldNotHaveAnyValidationErrors();
        }
    }

    [Property(DisplayName = "Validator should validate month")]
    public void ValidatorShouldValidateMonth(int month)
    {
        var result = validator.TestValidate(this.Request(month: month));

        if (1 <= month && month <= 12)
        {
            result.ShouldNotHaveValidationErrorFor(req => req.Month);
        } else
        {
            result.ShouldHaveValidationErrorFor(req => req.Month)
                .WithErrorCode("SpecialEpisode.Month.Invalid");
        }
    }

    [Property(DisplayName = "Validator should validate year")]
    public void ValidatorShouldValidateYear(int year)
    {
        var result = validator.TestValidate(this.Request(year: year));

        if (year >= MinYear)
        {
            result.ShouldNotHaveValidationErrorFor(req => req.Year);
        } else
        {
            result.ShouldHaveValidationErrorFor(req => req.Year)
                .WithErrorCode("SpecialEpisode.Year.TooLow");
        }
    }

    [Property(DisplayName = "Validator should validate TMDB season number")]
    public void ValidatorShouldValidateTmdbSeasonNumber(int? seasonNumber)
    {
        var result = validator.TestValidate(
            this.Request(tmdbSeasonNumber: seasonNumber, tmdbEpisodeNumber: seasonNumber is null ? null : 1));

        if (seasonNumber is null || seasonNumber >= 0)
        {
            result.ShouldNotHaveValidationErrorFor(req => req.TmdbSeasonNumber);
        } else
        {
            result.ShouldHaveValidationErrorFor(req => req.TmdbSeasonNumber)
                .WithErrorCode("SpecialEpisode.TmdbSeasonNumber.Invalid");
        }
    }

    [Property(DisplayName = "Validator should validate TMDB episode number")]
    public void ValidatorShouldValidateTmdbEpisodeNumber(int? episodeNumber)
    {
        var result = validator.TestValidate(
            this.Request(tmdbSeasonNumber: episodeNumber is null ? null : 1, tmdbEpisodeNumber: episodeNumber));

        if (episodeNumber is null || episodeNumber > 0)
        {
            result.ShouldNotHaveValidationErrorFor(req => req.TmdbEpisodeNumber);
        } else
        {
            result.ShouldHaveValidationErrorFor(req => req.TmdbEpisodeNumber)
                .WithErrorCode("SpecialEpisode.TmdbEpisodeNumber.Invalid");
        }
    }

    [Property(DisplayName =
        "Validator should validate that TMDB season number is not null if TMDB episode number is not null")]
    public void ValidatorShouldValidateTmdbSeasonNumberNotNull(PositiveInt? seasonNumber, int episodeNumber)
    {
        var result = validator.TestValidate(
            this.Request(tmdbSeasonNumber: seasonNumber?.Get, tmdbEpisodeNumber: episodeNumber));

        if (seasonNumber is not null)
        {
            result.ShouldNotHaveValidationErrorFor(req => req.TmdbSeasonNumber);
        } else
        {
            result.ShouldHaveValidationErrorFor(req => req.TmdbSeasonNumber)
                .WithErrorCode("SpecialEpisode.TmdbSeasonNumber.Null");
        }
    }

    [Property(DisplayName =
        "Validator should validate that TMDB episode number is not null if TMDB season number is not null")]
    public void ValidatorShouldValidateTmdbEpisodeNumberNotNull(int seasonNumber, PositiveInt? episodeNumber)
    {
        var result = validator.TestValidate(
            this.Request(tmdbSeasonNumber: seasonNumber, tmdbEpisodeNumber: episodeNumber?.Get));

        if (episodeNumber is not null)
        {
            result.ShouldNotHaveValidationErrorFor(req => req.TmdbEpisodeNumber);
        } else
        {
            result.ShouldHaveValidationErrorFor(req => req.TmdbEpisodeNumber)
                .WithErrorCode("SpecialEpisode.TmdbEpisodeNumber.Null");
        }
    }

    [ClassData(typeof(RottenTomatoesIdTestData))]
    [Theory(DisplayName = "Validator should validate Rotten Tomatoes ID")]
    public void ValidatorShouldValidateRottenTomatoesId(string? rottenTomatoesId, bool isValid)
    {
        var result = validator.TestValidate(this.Request(rottenTomatoesId: rottenTomatoesId));

        if (isValid)
        {
            result.ShouldNotHaveValidationErrorFor(req => req.RottenTomatoesId);
        } else
        {
            result.ShouldHaveValidationErrorFor(req => req.RottenTomatoesId)
                .WithErrorCode("SpecialEpisode.RottenTomatoesId.Invalid");
        }
    }

    private SpecialEpisodeRequest Request(
        IEnumerable<string>? titles = null,
        bool differentTitleSequenceNumbers = true,
        IEnumerable<string>? originalTitles = null,
        bool differentOriginalTitleSequenceNumbers = true,
        int sequenceNumber = 1,
        bool isWatched = false,
        bool isReleased = true,
        string network = "Test",
        int? month = null,
        int? year = null,
        string? rottenTomatoesId = null,
        int? tmdbSeasonNumber = null,
        int? tmdbEpisodeNumber = null) =>
        new(
            null,
            TitleRequests(titles, differentTitleSequenceNumbers),
            TitleRequests(originalTitles, differentOriginalTitleSequenceNumbers),
            sequenceNumber,
            isWatched,
            isReleased,
            network,
            month ?? DateTime.Now.Month,
            year ?? DateTime.Now.Year,
            tmdbSeasonNumber,
            tmdbEpisodeNumber,
            rottenTomatoesId);
}
