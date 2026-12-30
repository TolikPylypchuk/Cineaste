using System.Globalization;

using static Cineaste.Common.Constants;

namespace Cineaste.Shared.Validation.Lists;

public sealed class ListConfigurationRequestValidator : CineasteValidator<ListConfigurationRequest>
{
    public ListConfigurationRequestValidator()
        : base("ListConfiguration")
    {
        this.RuleFor(req => req.Culture)
            .NotNull()
            .WithErrorCode(this.ErrorCode(req => req.Culture, Null))
            .Must(IsCultureValid)
            .WithErrorCode(this.ErrorCode(req => req.Culture, Invalid));

        this.RuleFor(req => req.DefaultSeasonTitle)
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(req => req.DefaultSeasonTitle, Empty))
            .MaximumLength(MaxNameLength)
            .WithErrorCode(this.ErrorCode(req => req.DefaultSeasonTitle, TooLong));

        this.RuleFor(req => req.DefaultSeasonOriginalTitle)
            .NotEmpty()
            .WithErrorCode(this.ErrorCode(req => req.DefaultSeasonOriginalTitle, Empty))
            .MaximumLength(MaxNameLength)
            .WithErrorCode(this.ErrorCode(req => req.DefaultSeasonOriginalTitle, TooLong));

        this.RuleFor(req => req.FirstSortOrder)
            .IsInEnum()
            .WithErrorCode(this.ErrorCode(req => req.FirstSortOrder, Invalid));

        this.RuleFor(req => new { req.FirstSortOrder, req.SecondSortOrder })
            .Must(sortOrders => sortOrders.FirstSortOrder.IsByAnyTitle.Implies(sortOrders.SecondSortOrder.IsByYear) &&
                sortOrders.FirstSortOrder.IsByYear.Implies(sortOrders.SecondSortOrder.IsByTitleSimple))
            .WithErrorCode(this.ErrorCode(req => req.SecondSortOrder, Invalid));

        this.RuleFor(req => req.SortDirection)
            .IsInEnum()
            .WithErrorCode(this.ErrorCode(req => req.SortDirection, Invalid));
    }

    private bool IsCultureValid(string? culture)
    {
        if (culture is null)
        {
            return true;
        }

        try
        {
            CultureInfo.GetCultureInfo(culture, predefinedOnly: true);
            return true;
        } catch (CultureNotFoundException)
        {
            return false;
        }
    }
}
