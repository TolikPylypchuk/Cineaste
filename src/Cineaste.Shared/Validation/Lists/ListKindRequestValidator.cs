using System.Linq.Expressions;

using static Cineaste.Common.Constants;

namespace Cineaste.Shared.Validation.Lists;

public class ListKindRequestValidator : CineasteValidator<ListKindRequest>
{
    public ListKindRequestValidator()
        : base("Kind")
    {
        this.RuleFor(req => req.Name)
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(req => req.Name, Empty))
            .MaximumLength(MaxNameLength)
            .WithErrorCode(this.ErrorCode(req => req.Name, TooLong));

        this.RuleForColor(req => req.WatchedColor);
        this.RuleForColor(req => req.NotWatchedColor);
        this.RuleForColor(req => req.NotReleasedColor);
    }

    private void RuleForColor(Expression<Func<ListKindRequest, string>> propertyExpression) =>
        this.RuleFor(propertyExpression)
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(propertyExpression, Empty))
            .Matches(ColorHexRegex)
            .WithErrorCode(this.ErrorCode(propertyExpression, Invalid));
}
