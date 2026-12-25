using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Surcharge information if surchargeAdvice or refundSurchargeAdvice was created for the transaction.</summary>
public class Surcharge
{
    /// <summary>Transaction total before adding surcharge total.</summary>
    [JsonProperty("unadjustedTotal")]
    public PositiveAmountAndCurrency? UnadjustedTotal { get; set; }

    /// <summary>Amount of original unadjusted transaction still available for refund.</summary>
    [JsonProperty("unadjustedRefundableTotal")]
    public PositiveAmountAndCurrency? UnadjustedRefundableTotal { get; set; }

    /// <summary>Amount of adjusted transaction not surcharged still available for refund.</summary>
    [JsonProperty("unsurchargedRefundableTotal")]
    public NonNegativeAmountAndCurrency? UnsurchargedRefundableTotal { get; set; }

    /// <summary>Surcharge total.</summary>
    [JsonProperty("surchargeTotal")]
    public NonNegativeAmountAndCurrency? SurchargeTotal { get; set; }

    /// <summary>The merchant's surcharge rate. A value of 0.035 means 3.5%.</summary>
    [JsonProperty("rate")]
    public string? Rate { get; set; }
}
