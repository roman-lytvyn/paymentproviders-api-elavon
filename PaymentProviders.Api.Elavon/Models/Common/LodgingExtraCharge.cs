using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Total must be non-negative</summary>
public class LodgingExtraCharge
{
    /// <seealso cref="LodgingChargeReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Total amount for extra charge</summary>
    [JsonProperty("total")]
    public AmountAndCurrency? Total { get; set; }
}
