using Cineaste.Client.BaseUri;
using Cineaste.Client.Security;

namespace Cineaste.Client;

public static class RefitExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddCineasteRefitClients()
        {
            services.AddCineasteRefitClient<ICultureApi>();
            services.AddCineasteRefitClient<IIntegrationApi>();
            services.AddCineasteRefitClient<IListApi>();
            services.AddCineasteRefitClient<IMovieApi>();
            services.AddCineasteRefitClient<IRegularSeriesApi>();
            services.AddCineasteRefitClient<ILimitedSeriesApi>();
            services.AddCineasteRefitClient<IFranchiseApi>();

            return services;
        }

        private IHttpClientBuilder AddCineasteRefitClient<T>()
            where T : class =>
            services.AddRefitGeneratedClient<T>(provider =>
                new RefitSettings()
                {
                    ContentSerializer = new SystemTextJsonContentSerializer(
                        provider.GetRequiredService<IOptions<JsonSerializerOptions>>().Value),
                })
                .ConfigureHttpClient((provider, client) =>
                    client.BaseAddress = new Uri(provider.GetRequiredService<IBaseUriProvider>().BaseUri, "/api"))
                .AddHttpMessageHandler<AntiforgeryHandler>();
    }
}
