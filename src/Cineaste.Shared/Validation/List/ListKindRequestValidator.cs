using System.Linq.Expressions;

using static Cineaste.Common.Constants;

namespace Cineaste.Shared.Validation.List;

internal class ListKindRequestValidator : CineasteValidator<ListKindRequest>
{
    public ListKindRequestValidator()
        : base("Kind")
    {
        this.RuleFor(req => req.Name)
            .NotNull()
            .WithErrorCode(this.ErrorCode(req => req.Name, Null))
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(req => req.Name, Empty))
            .MaximumLength(MaxNameLength)
            .WithErrorCode(this.ErrorCode(req => req.Name, TooLong));

        this.RuleForColor(req => req.WatchedColor);
        this.RuleForColor(req => req.NotWatchedColor);
        this.RuleForColor(req => req.NotReleasedColor);
    }

    private void RuleForColor(Expression<Func<ListKindRequest, string>> propertyExpression)
    {
        this.RuleFor(propertyExpression)
            .NotNull()
            .WithErrorCode(this.ErrorCode(propertyExpression, Null))
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(propertyExpression, Empty));
    }
}
