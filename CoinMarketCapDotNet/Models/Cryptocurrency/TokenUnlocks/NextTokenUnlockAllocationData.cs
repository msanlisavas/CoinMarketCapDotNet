using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>The part of an unlock that belongs to one allocation.</summary>
    public class NextTokenUnlockAllocationData
    {
        /// <summary>The project's own label for the allocation, for example <c>Investors</c> or <c>Team</c>. Names are not normalised across projects.</summary>
        [JsonPropertyName("allocation_name")]
        public string? AllocationName { get; set; }

        /// <summary>How this allocation vests.</summary>
        [JsonPropertyName("vesting_type")]
        public string? VestingType { get; set; }

        /// <summary>Tokens released from this allocation.</summary>
        [JsonPropertyName("amount")]
        public double? Amount { get; set; }
    }
}
