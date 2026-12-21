using System.Text.Json.Serialization;
using CoinMarketCapDotNet.Models.General;

namespace CoinMarketCapDotNet.Models.Dex.Pairs
{
    /// <summary>Contract checks reported by the third-party scanner.</summary>
    public class DexPairThirdPartyScanData
    {
        [JsonPropertyName("open_source")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? OpenSource { get; set; }

        [JsonPropertyName("proxy")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? Proxy { get; set; }

        [JsonPropertyName("mintable")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? Mintable { get; set; }

        [JsonPropertyName("can_take_back_ownership")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? CanTakeBackOwnership { get; set; }

        [JsonPropertyName("owner_change_balance")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? OwnerChangeBalance { get; set; }

        [JsonPropertyName("hidden_owner")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? HiddenOwner { get; set; }

        [JsonPropertyName("self_destruct")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? SelfDestruct { get; set; }

        [JsonPropertyName("external_call")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? ExternalCall { get; set; }

        [JsonPropertyName("cannot_buy")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? CannotBuy { get; set; }

        [JsonPropertyName("cannot_sell_all")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? CannotSellAll { get; set; }

        [JsonPropertyName("slippage_modifiable")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? SlippageModifiable { get; set; }

        [JsonPropertyName("honeypot")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? Honeypot { get; set; }

        [JsonPropertyName("transfer_pausable")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? TransferPausable { get; set; }

        [JsonPropertyName("blacklisted")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? Blacklisted { get; set; }

        [JsonPropertyName("whitelisted")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? Whitelisted { get; set; }

        [JsonPropertyName("in_dex")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? InDex { get; set; }

        [JsonPropertyName("anti_whale")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? AntiWhale { get; set; }

        [JsonPropertyName("anti_whale_modifiable")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? AntiWhaleModifiable { get; set; }

        [JsonPropertyName("trading_cool_down")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? TradingCoolDown { get; set; }

        [JsonPropertyName("personal_slippage_modifiable")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? PersonalSlippageModifiable { get; set; }

        [JsonPropertyName("trust_list")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? TrustList { get; set; }

        [JsonPropertyName("true_token")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? TrueToken { get; set; }

        [JsonPropertyName("airdrop_scam")]
        [JsonConverter(typeof(NumericBoolConverter))]
        public bool? AirdropScam { get; set; }
    }
}
