using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CoinMarketCapDotNet.Api.General;

namespace CoinMarketCapDotNet.Api
{
    public partial class CoinMarketCapAPI
    {
        public partial class ToolsEndpoint
        {
            /// <summary>Returns CoinMarketCap's Postman collection for the API, as raw JSON. Dispose the document after use.</summary>
            /// <param name="cancellationToken">Cancellation token.</param>
            public Task<JsonDocument> GetPostmanCollectionAsync(CancellationToken cancellationToken = default) =>
                coinMarketCapAPI.GetDataAsync<JsonDocument>(Endpoints.Tools.Postman, cancellationToken);
        }
    }
}
