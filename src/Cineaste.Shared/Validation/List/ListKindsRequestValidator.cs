namespace Cineaste.Shared.Validation.List;

internal class ListKindsRequestValidator : CineasteValidator<ListKindsRequest>
{
    public ListKindsRequestValidator()
        : base("Kinds")
    {
        this.RuleFor(req => req.Kinds)
            .NotNull()
            .WithErrorCode(this.ErrorCode(req => req.Kinds, Null))
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(req => req.Kinds, Empty));

        this.RuleForEach(req => req.Kinds)
            .SetValidator(ListKindRequest.Validator)
            .WithErrorCode(this.ErrorCode(req => req.Kinds, Invalid));
    }
}
