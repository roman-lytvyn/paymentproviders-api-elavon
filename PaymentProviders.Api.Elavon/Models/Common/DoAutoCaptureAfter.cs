using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class DoAutoCaptureAfter
{
    /// <summary>Time unit. Can only be "day" or "hour". Case insensitive (i.e. hOuR is still valid).</summary>
    /// <seealso cref="DoAutoCaptureAfterTimeUnit"/>
    [JsonProperty("timeUnit")]
    public string? TimeUnit { get; set; }

    /// <summary>Count of time unit.</summary>
    [JsonProperty("count")]
    public long? Count { get; set; }
}
