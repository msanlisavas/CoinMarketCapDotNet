using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Pairs
{
    /// <summary>A DEX trading pair (v4), as returned by the spot pairs and pair quotes endpoints.</summary>
    public class DexPairData
    {
        /// <summary>A map of market quotes in different currency conversions. The default map included is USD.</summary>
        [JsonPropertyName("quote")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexPairQuoteEntry> Quote { get; set; } = new List<DexPairQuoteEntry>();

        /// <summary>The unique contract address for this spot pair.</summary>
        [JsonPropertyName("contract_address")]
        public string? ContractAddress { get; set; }

        /// <summary>The name of this spot pair.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>The id of this base asset in the spot pair.</summary>
        [JsonPropertyName("base_asset_id")]
        public string? BaseAssetId { get; set; }

        /// <summary>The ucid of this base asset in the spot pair.</summary>
        [JsonPropertyName("base_asset_ucid")]
        public string? BaseAssetUcid { get; set; }

        /// <summary>The name of this base asset in the spot pair.</summary>
        [JsonPropertyName("base_asset_name")]
        public string? BaseAssetName { get; set; }

        /// <summary>The symbol of this base asset in the spot pair.</summary>
        [JsonPropertyName("base_asset_symbol")]
        public string? BaseAssetSymbol { get; set; }

        /// <summary>The contract addres of this base asset in the spot pair.</summary>
        [JsonPropertyName("base_asset_contract_address")]
        public string? BaseAssetContractAddress { get; set; }

        /// <summary>The id of this quote asset in the spot pair.</summary>
        [JsonPropertyName("quote_asset_id")]
        public string? QuoteAssetId { get; set; }

        /// <summary>The ucid of this quote asset in the spot pair.</summary>
        [JsonPropertyName("quote_asset_ucid")]
        public string? QuoteAssetUcid { get; set; }

        /// <summary>The name of this quote asset in the spot pair.</summary>
        [JsonPropertyName("quote_asset_name")]
        public string? QuoteAssetName { get; set; }

        /// <summary>The symbol of this quote asset in the spot pair.</summary>
        [JsonPropertyName("quote_asset_symbol")]
        public string? QuoteAssetSymbol { get; set; }

        /// <summary>The contract addresss of this quote asset in the spot pair.</summary>
        [JsonPropertyName("quote_asset_contract_address")]
        public string? QuoteAssetContractAddress { get; set; }

        /// <summary>The id of this dex the spot pair is on.</summary>
        [JsonPropertyName("dex_id")]
        public string? DexId { get; set; }

        /// <summary>The name of this dex the spot pair is on.</summary>
        [JsonPropertyName("dex_slug")]
        public string? DexSlug { get; set; }

        /// <summary>The id of the network the spot pair is on.</summary>
        [JsonPropertyName("network_id")]
        public string? NetworkId { get; set; }

        /// <summary>The slug of the network the spot pair is on.</summary>
        [JsonPropertyName("network_slug")]
        public string? NetworkSlug { get; set; }

        /// <summary>Timestamp (ISO 8601) of the last time this record was updated.</summary>
        [JsonPropertyName("last_updated")]
        public DateTime? LastUpdated { get; set; }

        /// <summary>Timestamp (ISO 8601) when we started tracking this asset.</summary>
        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; }

        /// <summary>Number of transactions in past 24 hours</summary>
        [JsonPropertyName("num_transactions_24h")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? NumTransactions24h { get; set; }

        /// <summary>Number of holders of the asset</summary>
        [JsonPropertyName("holders")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? Holders { get; set; }

        /// <summary>Number of asset buys in the past 24 hours</summary>
        [JsonPropertyName("24h_no_of_buys")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? NoOfBuys24h { get; set; }

        /// <summary>Number of asset sells in the past 24 hours</summary>
        [JsonPropertyName("24h_no_of_sells")]
        [JsonConverter(typeof(LenientInt64Converter))]
        public long? NoOfSells24h { get; set; }

        /// <summary>When the pool of the asset was created</summary>
        [JsonPropertyName("pool_created")]
        public DateTime? PoolCreated { get; set; }

        /// <summary>Buy tax on the asset</summary>
        [JsonPropertyName("buy_tax")]
        public double? BuyTax { get; set; }

        /// <summary>Sell tax on the asset</summary>
        [JsonPropertyName("sell_tax")]
        public double? SellTax { get; set; }

        /// <summary>Security scan by Go+. All infomation and data relating to contract detection are based on public third party information. CoinMarketCap does not confirm or verify the accuracy or timeliness of such information and data. CoinMarketCap shall have no responsibility or liability for the accuracy of data, nor have the duty to review, confirm, verify or otherwise perform any inquiry or investigation as to the completeness, accuracy, sufficiency, integrity, reliability or timeliness of any such information or data provided. Only returned if passed in aux.</summary>
        [JsonPropertyName("security_scan")]
        [JsonConverter(typeof(NullTolerantListConverterFactory))]
        public List<DexPairSecurityScanData> SecurityScan { get; set; } = new List<DexPairSecurityScanData>();

        /// <summary>Base asset in the pool</summary>
        [JsonPropertyName("pool_base_asset")]
        public double? PoolBaseAsset { get; set; }

        /// <summary>Quote asset in the pool</summary>
        [JsonPropertyName("pool_quote_asset")]
        public double? PoolQuoteAsset { get; set; }

        /// <summary>Percentage of the base asset in the pool</summary>
        [JsonPropertyName("percent_pooled_base_asset")]
        public double? PercentPooledBaseAsset { get; set; }

        /// <summary>24 hours volume of the quote asset</summary>
        [JsonPropertyName("24h_volume_quote_asset")]
        public double? VolumeQuoteAsset24h { get; set; }

        /// <summary>Total supply of the quote asset</summary>
        [JsonPropertyName("total_supply_quote_asset")]
        public double? TotalSupplyQuoteAsset { get; set; }

        /// <summary>Total supply of the quote asset</summary>
        [JsonPropertyName("total_supply_base_asset")]
        public double? TotalSupplyBaseAsset { get; set; }

        /// <summary>Timestamp (ISO 8601) of the launch date for this exchange.</summary>
        [JsonPropertyName("date_launched")]
        public DateTime? DateLaunched { get; set; }

        /// <summary>A unique identifier used to fetch the next batch of results from the next API related API call, if applicable. scroll_id is an alternative to traditional pagingation techniques.</summary>
        [JsonPropertyName("scroll_id")]
        public string? ScrollId { get; set; }
    }
}
