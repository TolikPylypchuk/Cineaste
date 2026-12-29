using System.Text.Json.Serialization;

using Cineaste.Client.BaseUri;

namespace Cineaste.Client;

public static class RefitExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddCineasteRefitClients()
        {
            services.AddCineasteRefitClient<ICultureApi>(CultureApiContext.Default);
            services.AddCineasteRefitClient<IListApi>(ListApiContext.Default);
            services.AddCineasteRefitClient<IMovieApi>(MovieApiContext.Default);
            services.AddCineasteRefitClient<IRegularSeriesApi>(SeriesApiContext.Default);
            services.AddCineasteRefitClient<ILimitedSeriesApi>(LimitedSeriesApiContext.Default);
            services.AddCineasteRefitClient<IFranchiseApi>(FranchiseApiContext.Default);

            return services;
        }

        private IHttpClientBuilder AddCineasteRefitClient<T>(JsonSerializerContext context)
            where T : class =>
            services.AddRefitGeneratedClient<T>(provider =>
                new RefitSettings()
                {
                    ContentSerializer = new SystemTextJsonContentSerializer(
                        provider.GetRequiredService<IOptions<JsonSerializerOptions>>().Value),
                })
                .ConfigureHttpClient((provider, client) =>
                    client.BaseAddress = new Uri(provider.GetRequiredService<IBaseUriProvider>().BaseUri, "/api"));
    }
}
