using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class Signature
{
    /// <summary>Is signature expected?</summary>
    [JsonProperty("isExpected")]
    public bool? IsExpected { get; set; }

    /// <summary>Is signature available?</summary>
    [JsonProperty("isAvailable")]
    public bool? IsAvailable { get; set; }

    /// <summary>Was signature input requested but shopper declined to provide it?</summary>
    /// <seealso cref="TrueFalseOrUnknown"/>
    [JsonProperty("wasBypassed")]
    public string? WasBypassed { get; set; }
}
