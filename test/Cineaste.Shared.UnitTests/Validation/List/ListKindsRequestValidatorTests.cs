using Cineaste.Shared.Models.Lists;

namespace Cineaste.Shared.Validation.Lists;

public class ListKindsRequestValidatorTests
{
    private readonly ListKindsRequestValidator validator = new();

    [Fact(DisplayName = "Validator should validate that kinds are not null")]
    public void ValidatorShouldValidateKindsNotNull()
    {
        var result = validator.TestValidate(this.Request(null!));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kinds.Kinds.Empty");
    }

    [Fact(DisplayName = "Validator should validate that kinds are not empty")]
    public void ValidatorShouldValidateKindsNotEmpty()
    {
        var result = validator.TestValidate(this.Request([]));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kinds.Kinds.Empty");
    }

    [Fact(DisplayName = "Validator should validate that kinds are validated")]
    public void ValidatorShouldValidateKindsValidated()
    {
        var result = validator.TestValidate(this.Request([this.Request(name: String.Empty)]));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kind.Name.Empty");
    }

    [Fact(DisplayName = "Validator should validate that kinds are unique")]
    public void ValidatorShouldValidateKindsUnique()
    {
        var result = validator.TestValidate(this.Request([this.Request(name: "Kind"), this.Request(name: "Kind")]));

        result.ShouldHaveValidationErrors()
            .WithErrorCode("Kinds.Kinds.Overlap");
    }

    private ListKindsRequest Request(ImmutableValueList<ListKindRequest> kinds) =>
        new(kinds);

    private ListKindRequest Request(
        Guid? id = null,
        string name = "",
        string watchedColor = "#000000",
        string notWatchedColor = "#000000",
        string notReleasedColor = "#000000") =>
        new(id, name, watchedColor, notWatchedColor, notReleasedColor);
}
