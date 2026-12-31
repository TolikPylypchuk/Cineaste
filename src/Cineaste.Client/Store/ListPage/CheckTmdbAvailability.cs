using Cineaste.Shared.Models.External;

namespace Cineaste.Client.Store.ListPage;

public sealed record CheckTmdbAvailabilityAction;

public sealed record CheckTmdbAvailabilityResultAction(ApiResult<TmdbAvailabilityModel> Result)
    : ResultAction<TmdbAvailabilityModel>(Result);

public static class CheckTmdbAvailabilityReducers
{
    [ReducerMethod]
    public static ListPageState ReduceCheckTmdbAvailabilityResultAction(
        ListPageState state,
        CheckTmdbAvailabilityResultAction action) =>
        action.Handle(model => state with { IsTmdbAvailable = model.IsAvailable }, _ => state);
}

public sealed class CheckTmdbAvailabilityEffects(IIntegrationApi api)
{
    [EffectMethod(typeof(CheckTmdbAvailabilityAction))]
    public async Task HandleFetchListAction(IDispatcher dispatcher)
    {
        var result = await api.CheckTmdbAvailability().ToApiResultAsync();
        dispatcher.Dispatch(new CheckTmdbAvailabilityResultAction(result));
    }
}
