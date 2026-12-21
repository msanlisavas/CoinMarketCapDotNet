using System.Threading;
using System.Threading.Tasks;
using CoinMarketCapDotNet.Api.General;
using CoinMarketCapDotNet.Models.General;
using CoinMarketCapDotNet.Models.GlobalMetrics.AltcoinSeason;

namespace CoinMarketCapDotNet.Api
{
    public partial class CoinMarketCapAPI
    {
        public partial class GlobalMetricsEndpoint
        {
            /// <summary>Returns the latest Altcoin Season Index snapshot with yearly high/low statistics. Index scale 0-100; values above 75 suggest altcoin season, below 25 suggest Bitcoin season.</summary>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 15 minutes.
            /// Plan credit use: 1 API call credit per request.
            /// </remarks>
            public async Task<Response<AltcoinSeasonIndexLatestData>> GetAltcoinSeasonIndexLatestAsync(CancellationToken cancellationToken = default)
            {
                return await coinMarketCapAPI.GetDataAsync<Response<AltcoinSeasonIndexLatestData>>(Endpoints.AltcoinSeasonIndex.Latest, cancellationToken).ConfigureAwait(false);
            }

            /// <summary>Returns historical Altcoin Season Index data for a specified timeframe (7d, 30d, or 90d). Data points are sorted by timestamp (oldest first).</summary>
            /// <param name="timeframe">Timeframe for historical data. Valid values are 7d, 30d, and 90d. Default is 7d.</param>
            /// <param name="cancellationToken">Cancellation token.</param>
            /// <remarks>
            /// Cache / Update frequency: Every 15 minutes.
            /// Plan credit use: 1 API call credit per request.
            /// </remarks>
            public async Task<Response<AltcoinSeasonIndexHistoricalData>> GetAltcoinSeasonIndexHistoricalAsync(string? timeframe = null, CancellationToken cancellationToken = default)
            {
                var query = new QueryStringBuilder()
                    .Add("timeframe", timeframe);
                return await coinMarketCapAPI.GetDataAsync<Response<AltcoinSeasonIndexHistoricalData>>(query.AppendTo(Endpoints.AltcoinSeasonIndex.Historical), cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
