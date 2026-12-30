using System.ComponentModel;

namespace Cineaste.Shared.Models.Lists;

public sealed record ListConfigurationModel(
    string Culture,
    string DefaultSeasonTitle,
    string DefaultSeasonOriginalTitle,
    ListSortOrder FirstSortOrder,
    ListSortOrder SecondSortOrder,
    ListSortDirection SortDirection);
