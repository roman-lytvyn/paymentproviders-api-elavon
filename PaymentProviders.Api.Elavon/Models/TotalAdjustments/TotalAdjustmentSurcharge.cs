using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class TotalAdjustmentSurcharge
{
    /// <summary>Total Adjustment total before adding surcharge total</summary>
    [JsonProperty("unadjustedTotalAdjustment")]
    public AmountAndCurrency? UnadjustedTotalAdjustment { get; set; }

    /// <summary>Surcharge total</summary>
    [JsonProperty("surchargeTotal")]
    public AmountAndCurrency? SurchargeTotal { get; set; }

    /// <summary>The surcharge rate. A value of 0.035 means 3.5%.</summary>
    [JsonProperty("rate")]
    public string? Rate { get; set; }
}
