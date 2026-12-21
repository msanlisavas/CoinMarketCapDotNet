using System.Text.Json.Serialization;

namespace CoinMarketCapDotNet.Models.Cryptocurrency.TokenUnlocks
{
    /// <summary>One supply allocation, for example the team or the investors.</summary>
    public class TokenUnlockAllocationData
    {
        /// <summary>The project's own label for the allocation, for example <c>Investors</c> or <c>Team</c>. Names are not normalised across projects.</summary>
        [JsonPropertyName("allocation_name")]
        public string? AllocationName { get; set; }

        /// <summary>Tokens assigned to this allocation over the whole schedule.</summary>
        [JsonPropertyName("total_amount")]
        public double? TotalAmount { get; set; }

        /// <summary><c>total_amount</c> as percentage points of max supply.</summary>
        [JsonPropertyName("total_percentage")]
        public double? TotalPercentage { get; set; }

        /// <summary>Tokens of this allocation unlocked to date.</summary>
        [JsonPropertyName("unlocked_amount")]
        public double? UnlockedAmount { get; set; }

        /// <summary><c>unlocked_amount</c> as percentage points of max supply.</summary>
        [JsonPropertyName("unlocked_percentage")]
        public double? UnlockedPercentage { get; set; }

        /// <summary>Share of this allocation's own total that has unlocked: <c>unlocked_amount</c> / <c>total_amount</c> × 100. <c>100</c> means fully vested.</summary>
        [JsonPropertyName("unlock_progress")]
        public double? UnlockProgress { get; set; }
    }
}
