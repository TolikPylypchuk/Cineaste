namespace Cineaste.Application.Series;

public static class RegularSeriesMappingExtensions
{
    extension(RegularSeries regularSeries)
    {
        public RegularSeriesModel ToRegularSeriesModel(IPosterUrlProvider posterUrlProvider) =>
            new(
                regularSeries.Id.Value,
                regularSeries.AllTitles.ToTitleModels(isOriginal: false),
                regularSeries.AllTitles.ToTitleModels(isOriginal: true),
                regularSeries.WatchStatus,
                regularSeries.ReleaseStatus,
                regularSeries.Kind.ToListKindModel(),
                regularSeries.Seasons
                    .Select(season => season.ToSeasonModel(regularSeries, posterUrlProvider))
                    .ToImmutableList(),
                regularSeries.SpecialEpisodes
                    .Select(episode => episode.ToSpecialEpisodeModel(regularSeries, posterUrlProvider))
                    .ToImmutableList(),
                regularSeries.ImdbId?.Value,
                regularSeries.TmdbId?.Value,
                regularSeries.RottenTomatoesId?.Value,
                regularSeries.ImdbRating?.Value,
                regularSeries.TmdbRating?.Value,
                regularSeries.ActiveColor.HexValue,
                regularSeries.ListItem?.SequenceNumber ?? 0,
                posterUrlProvider.GetPosterUrl(regularSeries.Id, regularSeries.PosterHash),
                regularSeries.FranchiseItem.ToFranchiseItemInfoModel());

        public void Update(Validated<RegularSeriesRequest> request, SeriesKind kind)
        {
            regularSeries.ReplaceTitles(
                request.Value.Titles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: false);

            regularSeries.ReplaceTitles(
                request.Value.OriginalTitles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: true);

            regularSeries.WatchStatus = request.Value.WatchStatus;
            regularSeries.ReleaseStatus = request.Value.ReleaseStatus;
            regularSeries.Kind = kind;
            regularSeries.ImdbId = ImdbId.Nullable(request.Value.ImdbId);
            regularSeries.TmdbId = TmdbId.Nullable(request.Value.TmdbId);
            regularSeries.RottenTomatoesId = RottenTomatoesId.Nullable(request.Value.RottenTomatoesId);

            regularSeries.UpdateSeasons(request.Value.Seasons);
            regularSeries.UpdateSpecialEpisodes(request.Value.SpecialEpisodes);

            regularSeries.ListItem?.SetProperties(regularSeries);
        }

        private void UpdateSeasons(IReadOnlyCollection<SeasonRequest> requests)
        {
            var requestIds = requests.Select(req => req.Id).WhereValueNotNull().ToHashSet();

            foreach (var season in regularSeries.Seasons.Where(e => !requestIds.Contains(e.Id.Value)).ToList())
            {
                regularSeries.RemoveSeason(season);
            }

            foreach (var season in regularSeries.Seasons.Where(e => requestIds.Contains(e.Id.Value)))
            {
                season.Update(requests.First(req => req.Id == season.Id.Value));
            }

            foreach (var request in requests.Where(req => !req.Id.HasValue))
            {
                regularSeries.AddSeason(request.ToSeason());
            }
        }

        private void UpdateSpecialEpisodes(IReadOnlyCollection<SpecialEpisodeRequest> requests)
        {
            var requestIds = requests.Select(req => req.Id).WhereValueNotNull().ToHashSet();

            foreach (var episode in regularSeries.SpecialEpisodes.Where(e => !requestIds.Contains(e.Id.Value)).ToList())
            {
                regularSeries.RemoveSpecialEpisode(episode);
            }

            foreach (var episode in regularSeries.SpecialEpisodes.Where(e => requestIds.Contains(e.Id.Value)))
            {
                episode.Update(requests.First(req => req.Id == episode.Id.Value));
            }

            foreach (var request in requests.Where(req => !req.Id.HasValue))
            {
                regularSeries.AddSpecialEpisode(request.ToSpecialEpisode());
            }
        }
    }

    extension(Validated<RegularSeriesRequest> request)
    {
        public RegularSeries ToRegularSeries(Id<RegularSeries> id, SeriesKind kind) =>
            new(
                id,
                request.Value.ToTitles(),
                request.Value.Seasons.Select(ToSeason),
                request.Value.SpecialEpisodes.Select(ToSpecialEpisode),
                request.Value.WatchStatus,
                request.Value.ReleaseStatus,
                kind)
            {
                ImdbId = ImdbId.Nullable(request.Value.ImdbId),
                TmdbId = TmdbId.Nullable(request.Value.TmdbId),
                RottenTomatoesId = RottenTomatoesId.Nullable(request.Value.RottenTomatoesId)
            };
    }

    extension(Season season)
    {
        private SeasonModel ToSeasonModel(RegularSeries series, IPosterUrlProvider posterUrlProvider) =>
            new(
                season.Id.Value,
                season.AllTitles.ToTitleModels(isOriginal: false),
                season.AllTitles.ToTitleModels(isOriginal: true),
                season.SequenceNumber,
                season.WatchStatus,
                season.ReleaseStatus,
                season.Network,
                season.Parts
                    .Select(part => part.ToSeasonPartModel(series, posterUrlProvider))
                    .OrderBy(part => part.Period.StartYear)
                    .ThenBy(part => part.Period.StartMonth)
                    .ThenBy(part => part.Period.EndYear)
                    .ThenBy(part => part.Period.EndMonth)
                    .ToImmutableList(),
                season.TmdbRating?.Value);

        private void Update(SeasonRequest request)
        {
            season.ReplaceTitles(
                request.Titles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: false);

            season.ReplaceTitles(
                request.OriginalTitles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: true);

            season.WatchStatus = request.WatchStatus;
            season.ReleaseStatus = request.ReleaseStatus;
            season.Network = request.Network;
            season.SequenceNumber = request.SequenceNumber;

            var requestIds = request.Parts.Select(req => req.Id).WhereValueNotNull().ToHashSet();

            foreach (var part in season.Parts.Where(e => !requestIds.Contains(e.Id.Value)).ToList())
            {
                season.RemovePart(part);
            }

            foreach (var part in season.Parts.Where(e => requestIds.Contains(e.Id.Value)))
            {
                part.Update(request.Parts.First(req => req.Id == part.Id.Value));
            }

            foreach (var periodRequest in request.Parts.Where(req => !req.Id.HasValue))
            {
                season.AddPart(periodRequest.ToSeasonPart());
            }
        }
    }

    extension(SeasonPart seasonPart)
    {
        private SeasonPartModel ToSeasonPartModel(RegularSeries regularSeries, IPosterUrlProvider posterUrlProvider) =>
            new(
                seasonPart.Id.Value,
                seasonPart.Period.ToPeriodModel(),
                seasonPart.RottenTomatoesId?.Value,
                posterUrlProvider.GetPosterUrl(regularSeries.Id, seasonPart.Id, seasonPart.PosterHash));

        private void Update(SeasonPartRequest request)
        {
            seasonPart.Period = request.Period.ToReleasePeriod();
            seasonPart.RottenTomatoesId = RottenTomatoesId.Nullable(request.RottenTomatoesId);
        }
    }

    extension(SpecialEpisode episode)
    {
        private SpecialEpisodeModel ToSpecialEpisodeModel(
            RegularSeries regularSeries,
            IPosterUrlProvider posterUrlProvider) =>
            new(
                episode.Id.Value,
                episode.AllTitles.ToTitleModels(isOriginal: false),
                episode.AllTitles.ToTitleModels(isOriginal: true),
                episode.SequenceNumber,
                episode.IsWatched,
                episode.IsReleased,
                episode.Network,
                episode.Month.Value,
                episode.Year,
                episode.RottenTomatoesId?.Value,
                episode.TmdbSpecialEpisode?.SeasonNumber,
                episode.TmdbSpecialEpisode?.EpisodeNumber,
                episode.TmdbRating?.Value,
                posterUrlProvider.GetPosterUrl(regularSeries.Id, episode.Id, episode.PosterHash));

        private void Update(SpecialEpisodeRequest request)
        {
            episode.ReplaceTitles(
                request.Titles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: false);

            episode.ReplaceTitles(
                request.OriginalTitles.OrderBy(title => title.SequenceNumber).Select(title => title.Name),
                isOriginal: true);

            episode.Month = request.Month.ToMonth();
            episode.Year = request.Year;
            episode.IsWatched = request.IsWatched;
            episode.IsReleased = request.IsReleased;
            episode.Network = request.Network;
            episode.SequenceNumber = request.SequenceNumber;
            episode.TmdbSpecialEpisode =
                TmdbSpecialEpisode.Nullable(request.TmdbSeasonNumber, request.TmdbEpisodeNumber);
            episode.RottenTomatoesId = RottenTomatoesId.Nullable(request.RottenTomatoesId);
        }
    }

    extension(SeasonRequest request)
    {
        private Season ToSeason() =>
            new(
                Id.ForNullable<Season>(request.Id),
                request.ToTitles(),
                request.WatchStatus,
                request.ReleaseStatus,
                request.Network,
                request.SequenceNumber,
                request.Parts.Select(ToSeasonPart));
    }

    extension(SeasonPartRequest request)
    {
        private SeasonPart ToSeasonPart() =>
            new(Id.ForNullable<SeasonPart>(request.Id), request.Period.ToReleasePeriod())
            {
                RottenTomatoesId = RottenTomatoesId.Nullable(request.RottenTomatoesId)
            };
    }

    extension(SpecialEpisodeRequest request)
    {
        private SpecialEpisode ToSpecialEpisode() =>
            new(
                Id.ForNullable<SpecialEpisode>(request.Id),
                request.ToTitles(),
                request.Month.ToMonth(),
                request.Year,
                request.IsWatched,
                request.IsReleased,
                request.Network,
                request.SequenceNumber)
            {
                RottenTomatoesId = RottenTomatoesId.Nullable(request.RottenTomatoesId)
            };
    }
}
