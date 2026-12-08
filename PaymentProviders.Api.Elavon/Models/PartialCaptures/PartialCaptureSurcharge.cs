using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Surcharge information if surchargeAdvice was created for the transaction.</summary>
public class PartialCaptureSurcharge
{
    /// <summary>Surcharge total for the partial capture.</summary>
    [JsonProperty("surchargeTotal")]
    public NonNegativeAmountAndCurrency? SurchargeTotal { get; set; }

    /// <summary>The merchant's surcharge rate. A value of 0.035 means 3.5%.</summary>
    [JsonProperty("rate")]
    public string? Rate { get; set; }
}
