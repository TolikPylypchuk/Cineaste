namespace Cineaste.Shared.Models;

public record DataModel<T>(ImmutableList<T> Items);

public static class DataModel
{
    public static DataModel<T> Create<T>(ImmutableList<T> items) =>
        new(items);
}
