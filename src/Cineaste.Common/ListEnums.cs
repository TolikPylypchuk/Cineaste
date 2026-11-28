namespace Cineaste.Common;

public enum ListSortOrder
{
    ByTitle,
    ByOriginalTitle,
    ByTitleSimple,
    ByOriginalTitleSimple,
    ByYear
}

public static class ListSortOrderExtensions
{
    extension(ListSortOrder order)
    {
        public bool IsByTitle =>
            order == ListSortOrder.ByTitle || order == ListSortOrder.ByOriginalTitle;

        public bool IsByTitleSimple =>
            order == ListSortOrder.ByTitleSimple || order == ListSortOrder.ByOriginalTitleSimple;

        public bool IsByAnyTitle =>
            order.IsByTitle || order.IsByTitleSimple;

        public bool IsByYear =>
            order == ListSortOrder.ByYear;
    }
}
