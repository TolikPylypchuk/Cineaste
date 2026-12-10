namespace Cineaste.Shared.Models;

public record DataModel<T>(ImmutableList<T> Items);
