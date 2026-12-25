using System.ComponentModel;
using System.Text.Json.Serialization;

using Cineaste.Application.Services.Poster;
using Cineaste.Client;
using Cineaste.Client.Api;
using Cineaste.Client.BaseUri;
using Cineaste.Client.Navigation;
using Cineaste.Client.Problems;
using Cineaste.Components;
using Cineaste.Core.Converters;
using Cineaste.Endpoints;
using Cineaste.Json;
using Cineaste.OpenApi;
using Cineaste.Problems;
using Cineaste.ServiceDefaults;
using Cineaste.Services.BaseUri;
using Cineaste.Services.Poster;
using Cineaste.Shared.Json;

using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

using MudBlazor.Services;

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

builder.AddNpgsqlDbContext<CineasteDbContext>(
    DatabaseConstants.DatabaseResource,
    null,
    options => options
        .UseNpgsql(sql => sql.MigrationsHistoryTable(DatabaseConstants.MigrationsTableName).EnableRetryOnFailure())
        .UseSnakeCaseNamingConvention());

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
    options.Cookie.Name = "Cineaste.Antiforgery";
});

TypeDescriptor.AddAttributes(typeof(Id<CineasteUser>), new TypeConverterAttribute(typeof(IdConverter<CineasteUser>)));

builder.Services.AddHttpClient();
builder.Services.AddCineasteOpenApi(builder.Configuration);
builder.Services.AddCors();

var openApiCachePolicy = "OpenApi";

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(openApiCachePolicy, policy => policy.Expire(TimeSpan.FromHours(1)));
});

builder.Services
    .AddMemoryCache()
    .AddDistributedMemoryCache();

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddSingleton<IPosterUrlProvider, PosterUrlProvider>();

builder.Services.AddCineasteProblemDetails();

builder.Services.AddMudServices();
builder.Services.AddLocalization();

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
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapApiEndpoints();
app.MapAdditionalIdentityEndpoints();
app.MapDefaultEndpoints();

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

if (builder.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var provider = scope.ServiceProvider.GetRequiredService<TestDataProvider>();
    await provider.CreateTestDataIfNeeded();
}

await app.RunAsync();
