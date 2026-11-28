using System.ComponentModel;

using Cineaste.Shared.Validation.List;

namespace Cineaste.Shared.Models.List;

public sealed record ListConfigurationRequest(
    string Culture,
    string DefaultSeasonTitle,
    string DefaultSeasonOriginalTitle,
    ListSortOrder FirstSortOrder,
    ListSortOrder SecondSortOrder,
    ListSortDirection SortDirection) : IValidatable<ListConfigurationRequest>
{
    public static IValidator<ListConfigurationRequest> Validator { get; } = new ListConfigurationRequestValidator();
}
