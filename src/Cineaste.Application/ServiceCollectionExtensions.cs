using Cineaste.Application.Services;
using Cineaste.Application.Services.Imdb;
using Cineaste.Application.Services.List;
using Cineaste.Application.Services.Tmdb;
using Cineaste.Application.Services.User;

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using TMDbLib.Client;
using TMDbLib.Utilities.Serializer;

namespace Cineaste.Application;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplicationServices(IConfiguration config) =>
            services.AddScoped<CultureProvider>()
                .AddScoped<IDefaultListCreator, DefaultListCreator>()
                .AddScoped<ListService>()
                .AddScoped<ListSettingsService>()
                .AddScoped<MovieService>()
                .AddScoped<SeriesService>()
                .AddScoped<LimitedSeriesService>()
                .AddScoped<FranchiseService>()
                .AddScoped<IPosterProvider, PosterProvider>()
                .AddScoped<IUserRegistrationService, UserRegistrationService>()
                .AddImdbIntegration(config)
                .AddTmdbIntegration(config);

        private IServiceCollection AddImdbIntegration(IConfiguration config) =>
            services
                .Configure<ImdbOptions>(config.GetSection("Imdb"))
                .AddScoped<IImdbRatingProvider, DatasetImdbRatingProvider>()
                .AddScoped<IImdbRatingUpdater, DbImdbRatingUpdater>();

        private IServiceCollection AddTmdbIntegration(IConfiguration config) =>
            services
                .Configure<TmdbOptions>(config.GetSection("Tmdb"))
                .AddSingleton(sp =>
                {
                    var apiKey = sp.GetRequiredService<IOptions<TmdbOptions>>().Value.ApiKey;
                    var client = !String.IsNullOrEmpty(apiKey) ? new TMDbClient(apiKey) : null;
                    return new TmdbDataProvider(client, sp.GetRequiredService<ILogger<TmdbDataProvider>>());
                })
                .AddSingleton<ITmdbDataProvider>(sp => new CachingTmdbDataProvider(
                    sp.GetRequiredService<TmdbDataProvider>(),
                    sp.GetRequiredService<IDistributedCache>(),
                    TMDbJsonSerializer.Instance,
                    sp.GetRequiredService<IOptions<TmdbOptions>>()));
    }
}
