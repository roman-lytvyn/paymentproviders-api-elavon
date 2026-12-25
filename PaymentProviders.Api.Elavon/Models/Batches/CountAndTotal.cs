using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Count and total</summary>
public class CountAndTotal
{
    /// <summary>Count</summary>
    [JsonProperty("count")]
    public long? Count { get; set; }

    /// <summary>Total</summary>
    [JsonProperty("total")]
    public AmountAndCurrency? Total { get; set; }
}
