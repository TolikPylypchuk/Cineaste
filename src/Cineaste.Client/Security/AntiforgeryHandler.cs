using Cineaste.Shared.Models.Security;

using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Cineaste.Client.Security;

public sealed class AntiforgeryHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken token)
    {
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Head)
        {
            using var tokenRequest = new HttpRequestMessage(
                HttpMethod.Get, new Uri(request.RequestUri!, AntiforgeryConstants.TokenPath));

            tokenRequest.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var tokenResponse = await base.SendAsync(tokenRequest, token);
            tokenResponse.EnsureSuccessStatusCode();

            var result = await tokenResponse.Content.ReadFromJsonAsync<AntiforgeryTokenModel>(token);
            request.Headers.Add(AntiforgeryConstants.HeaderName, result!.Token);
        }

        return await base.SendAsync(request, token);
    }
}
