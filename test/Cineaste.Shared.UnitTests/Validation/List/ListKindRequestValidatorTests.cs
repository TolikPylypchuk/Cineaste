using Cineaste.Shared.Models.Lists;

namespace Cineaste.Shared.Validation.Lists;

public class ListKindRequestValidatorTests
{
    private readonly ListKindRequestValidator validator = new();

    [Theory(DisplayName = "Validator should validate that name is not empty")]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatorShouldValidateNameNotEmpty(string? name)
    {
        var result = validator.TestValidate(this.Request(name: name!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.Name.Empty");
    }

    [Fact(DisplayName = "Validator should validate that name is not too long")]
    public void ValidatorShouldValidateNameNotTooLong()
    {
        var result = validator.TestValidate(this.Request(name: new string('A', 101)));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.Name.TooLong");
    }

    [Theory(DisplayName = "Validator should validate that the watched color is not empty")]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatorShouldValidateWatchedColorNotEmpty(string? watchedColor)
    {
        var result = validator.TestValidate(this.Request(watchedColor: watchedColor!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.WatchedColor.Empty");
    }

    [Theory(DisplayName = "Validator should validate that the watched color is a valid color")]
    [InlineData("abc")]
    [InlineData("#00000000")]
    public void ValidatorShouldValidateWatchedColorValidColor(string? watchedColor)
    {
        var result = validator.TestValidate(this.Request(watchedColor: watchedColor!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.WatchedColor.Invalid");
    }

    [Theory(DisplayName = "Validator should validate that the not-watched color is not empty")]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatorShouldValidateNotWatchedColorNotEmpty(string? notWatchedColor)
    {
        var result = validator.TestValidate(this.Request(notWatchedColor: notWatchedColor!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.NotWatchedColor.Empty");
    }

    [Theory(DisplayName = "Validator should validate that the not-watched color is a valid color")]
    [InlineData("abc")]
    [InlineData("#00000000")]
    public void ValidatorShouldValidateNotWatchedColorValidColor(string? notWatchedColor)
    {
        var result = validator.TestValidate(this.Request(notWatchedColor: notWatchedColor!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.NotWatchedColor.Invalid");
    }

    [Theory(DisplayName = "Validator should validate that the not-released color is not empty")]
    [InlineData(null)]
    [InlineData("")]
    public void ValidatorShouldValidateNotReleasedColorNotEmpty(string? notReleasedColor)
    {
        var result = validator.TestValidate(this.Request(notReleasedColor: notReleasedColor!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.NotReleasedColor.Empty");
    }

    [Theory(DisplayName = "Validator should validate that the not-released color is a valid color")]
    [InlineData("abc")]
    [InlineData("#00000000")]
    public void ValidatorShouldValidateNotReleasedColorValidColor(string? notReleasedColor)
    {
        var result = validator.TestValidate(this.Request(notReleasedColor: notReleasedColor!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.NotReleasedColor.Invalid");
    }

    private ListKindRequest Request(
        Guid? id = null,
        string name = "",
        string watchedColor = "#000000",
        string notWatchedColor = "#000000",
        string notReleasedColor = "#000000") =>
        new(id, name, watchedColor, notWatchedColor, notReleasedColor);
}
