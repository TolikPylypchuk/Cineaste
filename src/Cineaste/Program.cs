using System.ComponentModel;
using System.Text.Json.Serialization;

using Cineaste.Application.External.Imdb;
using Cineaste.Application.Posters;
using Cineaste.BaseUri;
using Cineaste.Client;
using Cineaste.Client.Api;
using Cineaste.Client.BaseUri;
using Cineaste.Client.Navigation;
using Cineaste.Client.Problems;
using Cineaste.Client.Security;
using Cineaste.Components;
using Cineaste.Core.Converters;
using Cineaste.Endpoints;
using Cineaste.Jobs;
using Cineaste.Json;
using Cineaste.OpenApi;
using Cineaste.Posters;
using Cineaste.Problems;
using Cineaste.ServiceDefaults;
using Cineaste.Shared.Json;
using Cineaste.Shared.Models.Security;

using Hangfire;
using Hangfire.PostgreSql;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

using MudBlazor.Services;

using Npgsql;

using Scalar.AspNetCore;

using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 100L * 1024 * 1024; // 100 MB
});

builder.AddServiceDefaults();

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents()
    .AddAuthenticationStateSerialization();

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;

    var chain = options.SerializerOptions.TypeInfoResolverChain;
    chain.Add(CultureApiContext.Default);
    chain.Add(IntegrationApiContext.Default);
    chain.Add(ListApiContext.Default);
    chain.Add(MovieApiContext.Default);
    chain.Add(SeriesApiContext.Default);
    chain.Add(LimitedSeriesApiContext.Default);
    chain.Add(FranchiseApiContext.Default);

    var converters = options.SerializerOptions.Converters;
    converters.Add(new JsonStringEnumConverter());
    converters.Add(new ImmutableValueListConverterFactory());
    converters.Add(new IdJsonConverterFactory());
    converters.Add(new ValidatedJsonConverterFactory());
});

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50L * 1024 * 1024; // 50 MB
});

builder.AddNpgsqlDataSource(DatabaseConstants.DatabaseResource);

builder.Services.AddDbContext<CineasteDbContext>((sp, options) =>
    options
        .UseNpgsql(
            sp.GetRequiredService<NpgsqlDataSource>(),
            sql => sql.MigrationsHistoryTable(DatabaseConstants.MigrationsTableName).EnableRetryOnFailure())
        .UseSnakeCaseNamingConvention());

builder.EnrichNpgsqlDbContext<CineasteDbContext>();

builder.Services.AddIdentityCore<CineasteUser>()
    .AddEntityFrameworkStores<CineasteDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders()
    .AddClaimsPrincipalFactory<CineasteClaimsPrincipalFactory>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
}).AddIdentityCookies(cookies =>
{
    cookies.ApplicationCookie?.Configure(options =>
    {
        options.Cookie.Name = "Cineaste.Identity";
        options.LoginPath = NavigationPages.LoginPage;
        options.ReturnUrlParameter = NavigationPages.ReturnUrlParameter;
    });
});

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddAuthorization();

builder.Services.AddDataProtection()
    .SetApplicationName(nameof(Cineaste))
    .PersistKeysToDbContext<CineasteDbContext>();

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = AntiforgeryConstants.CookieName;
    options.HeaderName = AntiforgeryConstants.HeaderName;
});

TypeDescriptor.AddAttributes(typeof(Id<CineasteUser>), new TypeConverterAttribute(typeof(IdConverter<CineasteUser>)));

var connectionString = builder.Configuration.GetConnectionString(DatabaseConstants.DatabaseResource)!;

builder.Services.AddHangfire(config => config
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(
        options => options.UseNpgsqlConnection(connectionString),
        new() { PrepareSchemaIfNecessary = false }));

builder.Services.AddHangfireServer();

builder.Services
    .AddMemoryCache()
    .AddDistributedMemoryCache();

builder.Services.AddValidation();

builder.Services.AddHttpClient();
builder.Services.AddCineasteOpenApi(builder.Configuration);
builder.Services.AddCors();

var openApiCachePolicy = "OpenApi";

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(openApiCachePolicy, policy => policy.Expire(TimeSpan.FromHours(1)));
});

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddSingleton<IPosterUrlProvider, PosterUrlProvider>();

builder.Services.AddCineasteProblemDetails();

builder.Services.AddMudServices();
builder.Services.AddLocalization();

builder.Services.AddTransient<AntiforgeryHandler>();

builder.Services.AddCineasteRefitClients();
builder.Services.AddCineasteFluxor();

builder.Services.AddScoped<IPageNavigator, PageNavigator>();
builder.Services.AddScoped<IProblemLocalizer, ProblemLocalizer>();
builder.Services.AddSingleton<IBaseUriProvider, ServerBaseUriProvider>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<TestDataProvider>();
}

var app = builder.Build();

app.UseOutputCache();

if (app.Environment.IsDevelopment())
{
    app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapApiEndpoints();
app.MapAdditionalIdentityEndpoints();
app.MapDefaultEndpoints();

app.MapGet(AntiforgeryConstants.TokenPath, (IAntiforgery antiforgery, HttpContext context) =>
{
    var tokens = antiforgery.GetAndStoreTokens(context);
    return Results.Ok(new AntiforgeryTokenModel(tokens.RequestToken));
});

app.MapStaticAssets();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().CacheOutput(openApiCachePolicy);
    app.MapScalarApiReference(options => options.SortTagsAlphabetically());
}

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Cineaste.Client._Imports).Assembly);

app.MapFallback("/api/{**path}", (string path) =>
    TypedResults.Problem(
        type: "/problem/not-found",
        statusCode: StatusCodes.Status404NotFound,
        title: ReasonPhrases.GetReasonPhrase(StatusCodes.Status404NotFound),
        detail: "The requested resource was not found",
        instance: $"/api/{path}"));

app.ConfigureScheduledJobs();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CineasteDbContext>();
    if (!await dbContext.SavedImdbRatings.AnyAsync())
    {
        var imdbRatingImporter = scope.ServiceProvider.GetRequiredService<IImdbRatingImporter>();
        await imdbRatingImporter.ImportImdbRatings();
    }
}

if (builder.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var provider = scope.ServiceProvider.GetRequiredService<TestDataProvider>();
    await provider.CreateTestDataIfNeeded();
}

await app.RunAsync();
