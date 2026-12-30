using System.ComponentModel;
using System.Globalization;

using Cineaste.Shared.Models.Lists;

namespace Cineaste.Shared.Validation.Lists;

public class ListConfigurationRequestValidatorTests
{
    public static Arbitrary<CultureInfo> ArbitraryCultureInfo =>
        new ArbitraryCultureInfo();

    private readonly ListConfigurationRequestValidator validator = new();

    [Fact(DisplayName = "Validator should validate that culture is not null")]
    public void ValidatorShouldValidateCultureNotNull()
    {
        var result = validator.TestValidate(this.Request(culture: null!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("ListConfiguration.Culture.Null");
    }

    [Property(DisplayName = "Validator should validate that culture is valid for any valid CultureInfo")]
    public void ValidatorShouldValidateCultureValidCultureInfo(CultureInfo culture)
    {
        var result = validator.TestValidate(this.Request(culture: culture.Name));

        result.ShouldNotHaveValidationErrorFor(req => req.Culture);
    }

    [Theory(DisplayName = "Validator should validate that culture is valid")]
    [InlineData("abc")]
    [InlineData("invalid")]
    [InlineData("xx-YY")]
    public void ValidatorShouldValidateCultureValid(string culture)
    {
        var result = validator.TestValidate(this.Request(culture: culture));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("ListConfiguration.Culture.Invalid");
    }

    [Theory(DisplayName = "Validator should validate that default season title is not null")]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatorShouldValidateDefaultSeasonTitleNotEmpty(string? defaultSeasonTitle)
    {
        var result = validator.TestValidate(this.Request(defaultSeasonTitle: defaultSeasonTitle!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("ListConfiguration.DefaultSeasonTitle.Empty");
    }

    [Fact(DisplayName = "Validator should validate that default season title is not too long")]
    public void ValidatorShouldValidateDefaultSeasonTitleNotTooLong()
    {
        var result = validator.TestValidate(this.Request(defaultSeasonTitle: new string('A', 101)));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("ListConfiguration.DefaultSeasonTitle.TooLong");
    }

    [Theory(DisplayName = "Validator should validate that default season original title is not null")]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatorShouldValidateDefaultSeasonOriginalTitleNotEmpty(string? defaultSeasonOriginalTitle)
    {
        var result = validator.TestValidate(this.Request(defaultSeasonOriginalTitle: defaultSeasonOriginalTitle!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("ListConfiguration.DefaultSeasonOriginalTitle.Empty");
    }

    [Fact(DisplayName = "Validator should validate that default season original title is not too long")]
    public void ValidatorShouldValidateDefaultSeasonOriginalTitleNotTooLong()
    {
        var result = validator.TestValidate(this.Request(defaultSeasonOriginalTitle: new string('A', 101)));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("ListConfiguration.DefaultSeasonOriginalTitle.TooLong");
    }

    [Property(DisplayName = "Validator should validate that the first sort order is valid")]
    public void ValidatorShouldValidateFirstSortOrderValid(int sortOrder)
    {
        var listSortOrder = (ListSortOrder)sortOrder;
        var result = validator.TestValidate(this.Request(firstSortOrder: listSortOrder));

        if (Enum.IsDefined(listSortOrder))
        {
            result.ShouldNotHaveValidationErrorFor(req => req.FirstSortOrder);

        } else
        {
            result.ShouldHaveValidationErrors()
                .WithErrorCode("ListConfiguration.FirstSortOrder.Invalid");
        }
    }

    [Property(DisplayName = "Validator should validate that the second sort order is valid")]
    public void ValidatorShouldValidateSecondSortOrderValid(int sortOrder)
    {
        var listSortOrder = (ListSortOrder)sortOrder;
        var result = validator.TestValidate(this.Request(secondSortOrder: listSortOrder));

        if (!Enum.IsDefined(listSortOrder))
        {
            result.ShouldHaveValidationErrors()
                .WithErrorCode("ListConfiguration.SecondSortOrder.Invalid");
        }
    }

    [Property(DisplayName = "Validator should validate that sort orders are valid")]
    public void ValidatorShouldValidateSortOrdersValid(ListSortOrder firstSortOrder, ListSortOrder secondSortOrder)
    {
        var result = validator.TestValidate(
            this.Request(firstSortOrder: firstSortOrder, secondSortOrder: secondSortOrder));

        if (firstSortOrder != ListSortOrder.ByYear && secondSortOrder != ListSortOrder.ByYear ||
            firstSortOrder == ListSortOrder.ByYear &&
            secondSortOrder is ListSortOrder.ByTitle or ListSortOrder.ByOriginalTitle or ListSortOrder.ByYear)
        {
            result.ShouldHaveValidationErrors()
                .WithErrorCode("ListConfiguration.SecondSortOrder.Invalid");
        } else
        {
            result.ShouldNotHaveAnyValidationErrors();
        }
    }

    [Property(DisplayName = "Validator should validate that the sort direction is valid")]
    public void ValidatorShouldValidateSortDirectionValid(int sortDirection)
    {
        var listSortDirection = (ListSortDirection)sortDirection;
        var result = validator.TestValidate(this.Request(sortDirection: listSortDirection));

        if (Enum.IsDefined(listSortDirection))
        {
            result.ShouldNotHaveAnyValidationErrors();
        } else
        {
            result.ShouldHaveValidationErrors()
                .WithErrorCode("ListConfiguration.SortDirection.Invalid");
        }
    }

    private ListConfigurationRequest Request(
        string culture = "",
        string defaultSeasonTitle = "Season #",
        string defaultSeasonOriginalTitle = "Season #",
        ListSortOrder firstSortOrder = ListSortOrder.ByTitle,
        ListSortOrder secondSortOrder = ListSortOrder.ByYear,
        ListSortDirection sortDirection = ListSortDirection.Ascending) =>
        new(culture, defaultSeasonTitle, defaultSeasonOriginalTitle, firstSortOrder, secondSortOrder, sortDirection);
}
