using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>BillingInterval</summary>
public class BillingInterval
{
    /// <summary>Unit of time for a</summary>
    /// <seealso cref="TimeUnit"/>
    [JsonProperty("timeUnit")]
    public string? TimeUnit { get; set; }

    /// <summary>A count of time units.</summary>
    [JsonProperty("count")]
    public long? Count { get; set; }
}
