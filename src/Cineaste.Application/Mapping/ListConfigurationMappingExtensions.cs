using System.Globalization;

namespace Cineaste.Application.Mapping;

internal static class ListConfigurationMappingExtensions
{
    extension(ListConfiguration config)
    {
        public ListConfigurationModel ToListConfigurationModel() =>
            new(
                config.Culture.Name,
                config.DefaultSeasonTitle,
                config.DefaultSeasonOriginalTitle,
                config.SortingConfiguration.FirstSortOrder,
                config.SortingConfiguration.SecondSortOrder,
                config.SortingConfiguration.SortDirection);

        public void Update(Validated<ListConfigurationRequest> request)
        {
            config.Culture = new CultureInfo(request.Value.Culture);
            config.DefaultSeasonTitle = request.Value.DefaultSeasonTitle;
            config.DefaultSeasonOriginalTitle = request.Value.DefaultSeasonOriginalTitle;
            config.SortingConfiguration.FirstSortOrder = request.Value.FirstSortOrder;
            config.SortingConfiguration.SecondSortOrder = request.Value.SecondSortOrder;
            config.SortingConfiguration.SortDirection = request.Value.SortDirection;
        }
    }
}
