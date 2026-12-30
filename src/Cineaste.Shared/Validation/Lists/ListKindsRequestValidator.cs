namespace Cineaste.Shared.Validation.Lists;

public class ListKindsRequestValidator : CineasteValidator<ListKindsRequest>
{
    public ListKindsRequestValidator()
        : base("Kinds")
    {
        this.RuleFor(req => req.Kinds)
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(req => req.Kinds, Empty))
            .Must(kinds => kinds?.Count == kinds?.Select(kind => kind?.Name).Distinct().Count())
            .WithErrorCode(this.ErrorCode(req => req.Kinds, Overlap));

        this.RuleForEach(req => req.Kinds)
            .SetValidator(ListKindRequest.Validator)
            .WithErrorCode(this.ErrorCode(req => req.Kinds, Invalid));
    }
}
