using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Quo.OpenApiClientUtil.Abstract;
using Soenneker.Quo.HttpClients.Abstract;
using Soenneker.Quo.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Quo.OpenApiClientUtil;

/// <inheritdoc cref="IQuoOpenApiClientUtil" />
public sealed class QuoOpenApiClientUtil : IQuoOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<QuoOpenApiClient> _client;

    public QuoOpenApiClientUtil(IQuoOpenApiHttpClient httpClientUtil, IConfiguration _)
    {
        _client = new AsyncSingleton<QuoOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IQuoOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.ToString().TrimEnd('/')
            };

            return new QuoOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<QuoOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
