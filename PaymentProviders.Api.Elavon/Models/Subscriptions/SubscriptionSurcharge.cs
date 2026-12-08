using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Surcharge information if surchargeAdvice was created for the subscription</summary>
public class SubscriptionSurcharge
{
    /// <summary>Plan total amount after adding surcharge</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>Plan initial amount after adding surcharge</summary>
    [JsonProperty("initialTotal")]
    public PositiveAmountAndCurrency? InitialTotal { get; set; }

    /// <summary>The surcharge rate. A value of 0.035 means 3.5%</summary>
    [JsonProperty("rate")]
    public string? Rate { get; set; }

    /// <summary>Plan surcharge amount on total</summary>
    [JsonProperty("surchargeTotal")]
    public PositiveAmountAndCurrency? SurchargeTotal { get; set; }

    /// <summary>Plan surcharge amount on initial total</summary>
    [JsonProperty("surchargeInitialTotal")]
    public PositiveAmountAndCurrency? SurchargeInitialTotal { get; set; }
}
