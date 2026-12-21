using System.Net;

using Cineaste.Application.Models;
using Cineaste.Application.Services.Poster;

using RichardSzalay.MockHttp;

namespace Cineaste.Application.Services;

public sealed class PosterProviderTests(DbFixture dbFixture, ITestOutputHelper output)
    : TestClassBase(dbFixture)
{
    private readonly ILogger<PosterProvider> logger = XUnitLogger.Create<PosterProvider>(output);

    [Fact(DisplayName = "FetchPoster should fetch a poster from a URL")]
    public async Task FetchPosterShouldFetchPosterFromUrl()
    {
        // Arrange

        var mockHttp = new MockHttpMessageHandler();

        var provider = this.CreatePosterProvider(mockHttp);

        var request = this.data.CreatePosterUrlRequest();

        var expectedContent = this.data.CreatePosterContent();

        this.SetUpHttp(mockHttp, request.Value.Url, HttpStatusCode.OK, expectedContent);

        // Act

        var actualContent = await provider.FetchPoster(request, TestContext.Current.CancellationToken);

        // Assert

        Assert.Equal(expectedContent.Type, actualContent.Type);
        Assert.Equal(expectedContent.Length, actualContent.Length);

        var expectedData = new byte[expectedContent.Length];
        expectedContent.GetStream().ReadExactly(expectedData);

        var actualData = new byte[actualContent.Length];
        expectedContent.GetStream().ReadExactly(actualData);

        Assert.Equal(expectedData, actualData);
    }

    [Fact(DisplayName = "FetchPoster should throw is response is not successful")]
    public async Task FetchPosterShouldThrowIfResponseNotSuccessful()
    {
        // Arrange

        var mockHttp = new MockHttpMessageHandler();

        var provider = this.CreatePosterProvider(mockHttp);

        var request = this.data.CreatePosterUrlRequest();

        var statusCode = HttpStatusCode.NotFound;
        this.SetUpHttp(mockHttp, request.Value.Url, statusCode);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<PosterFetchResponseException>(() => provider.FetchPoster(
            request, TestContext.Current.CancellationToken));

        Assert.Equal(request.Value.Url, exception.Url);
        Assert.Equal((int)statusCode, exception.Response.StatusCode);
    }

    [Fact(DisplayName = "FetchPoster should throw is response has no content type")]
    public async Task FetchPosterShouldThrowIfResponseHasNoContentType()
    {
        // Arrange

        var mockHttp = new MockHttpMessageHandler();

        var provider = this.CreatePosterProvider(mockHttp);

        var request = this.data.CreatePosterUrlRequest();

        this.SetUpHttp(mockHttp, request.Value.Url, HttpStatusCode.OK, contentType: null);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<NoPosterContentTypeException>(() => provider.FetchPoster(
            request, TestContext.Current.CancellationToken));

        Assert.Equal(request.Value.Url, exception.Url);
    }

    [Fact(DisplayName = "FetchPoster should throw is response has no content length")]
    public async Task FetchPosterShouldThrowIfResponseHasNoContentLength()
    {
        // Arrange

        var mockHttp = new MockHttpMessageHandler();

        var provider = this.CreatePosterProvider(mockHttp);

        var request = this.data.CreatePosterUrlRequest();

        this.SetUpHttp(
            mockHttp, request.Value.Url, HttpStatusCode.OK, contentType: DataFixture.PosterType, contentLength: null);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<NoPosterContentLengthException>(() => provider.FetchPoster(
            request, TestContext.Current.CancellationToken));

        Assert.Equal(request.Value.Url, exception.Url);
    }

    [Theory(DisplayName = "FetchPoster should throw is response has invalid content type")]
    [InlineData("application/json")]
    [InlineData("application/octet-stream")]
    [InlineData("text/html")]
    [InlineData("text/plain")]
    public async Task FetchPosterShouldThrowIfResponseHasInvalidContentType(string contentType)
    {
        // Arrange

        var mockHttp = new MockHttpMessageHandler();

        var provider = this.CreatePosterProvider(mockHttp);

        var request = this.data.CreatePosterUrlRequest();

        this.SetUpHttp(
            mockHttp,
            request.Value.Url,
            HttpStatusCode.OK,
            contentType: contentType,
            contentLength: DataFixture.PosterData.Length);

        // Act + Assert

        var exception = await Assert.ThrowsAsync<UnsupportedPosterTypeException>(() => provider.FetchPoster(
            request, TestContext.Current.CancellationToken));

        Assert.Equal(contentType, exception.ContentType);
    }

    [Fact(DisplayName = "FetchPoster should throw is HttpClient cancels")]
    public async Task FetchPosterShouldThrowIfHttpClientCancels()
    {
        // Arrange

        var mockHttp = new MockHttpMessageHandler();

        var provider = this.CreatePosterProvider(mockHttp);

        var request = this.data.CreatePosterUrlRequest();

        var expectedException = new OperationCanceledException();
        this.SetUpHttpException(mockHttp, request.Value.Url, expectedException);

        // Act + Assert

        var actualException = await Assert.ThrowsAsync<OperationCanceledException>(() => provider.FetchPoster(
            request, TestContext.Current.CancellationToken));

        Assert.Same(expectedException, actualException);
    }

    [Fact(DisplayName = "FetchPoster should throw is HttpClient throws")]
    public async Task FetchPosterShouldThrowIfHttpClientThrows()
    {
        // Arrange

        var mockHttp = new MockHttpMessageHandler();

        var provider = this.CreatePosterProvider(mockHttp);

        var request = this.data.CreatePosterUrlRequest();

        var expectedException = new InvalidOperationException();
        this.SetUpHttpException(mockHttp, request.Value.Url, expectedException);

        // Act + Assert

        var actualException = await Assert.ThrowsAsync<PosterFetchException>(() => provider.FetchPoster(
            request, TestContext.Current.CancellationToken));

        Assert.Same(expectedException, actualException.InnerException);
    }

    private PosterProvider CreatePosterProvider(MockHttpMessageHandler mockHttp) =>
        new(mockHttp.ToHttpClient(), this.logger);

    private void SetUpHttp(
        MockHttpMessageHandler mockHttp,
        string url,
        HttpStatusCode statusCode,
        StreamableContent content) =>
        this.SetUpHttp(mockHttp, url, statusCode, content.GetStream(), content.Type, content.Length);

    private void SetUpHttp(
        MockHttpMessageHandler mockHttp,
        string url,
        HttpStatusCode statusCode,
        Stream? stream = null,
        string? contentType = null,
        long? contentLength = null)
    {
        var content = new StreamContent(stream is not null && contentType is not null && contentLength is not null
            ? stream
            : Stream.Null);

        content.Headers.ContentType = contentType is not null ? new(contentType) : null;
        content.Headers.ContentLength = contentLength;

        mockHttp.When(HttpMethod.Get, url)
            .Respond(statusCode, content);
    }

    private void SetUpHttpException(
        MockHttpMessageHandler mockHttp,
        string url,
        Exception exception) =>
        mockHttp.When(HttpMethod.Get, url)
            .Respond(req =>
            {
                throw exception;
            });
}
