using System.Diagnostics.CodeAnalysis;

using Cineaste.Client.Store.ListSettingsPage;

namespace Cineaste.Client.Store.ListPage;

[SuppressMessage(
    "Reliability",
    "CA2009:Do not call ToImmutableCollection on an ImmutableCollection value",
    Justification = "The list items should be cast to their base class")]
public sealed class UpdateListKinds
{
    [ReducerMethod]
    public static ListPageState ReduceUpdateListMovieKindsResultAction(
        ListPageState state,
        UpdateListMovieKindsResultAction action) =>
        action.Handle(
            onSuccess: kinds => state with { AvailableMovieKinds = kinds.Items.ToImmutableList<ListKindModel>() },
            onFailure: problem => state);

    [ReducerMethod]
    public static ListPageState ReduceUpdateListSeriesKindsResultAction(
        ListPageState state,
        UpdateListMovieKindsResultAction action) =>
        action.Handle(
            onSuccess: kinds => state with { AvailableSeriesKinds = kinds.Items.ToImmutableList<ListKindModel>() },
            onFailure: problem => state);
}
