using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>BLIK object containing a six-digit code. This value is not returned.</summary>
public class Blik
{
    /// <summary>Six-digit BLIK code.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }
}
