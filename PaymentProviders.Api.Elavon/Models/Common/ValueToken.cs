using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Tokenized value</summary>
public class ValueToken
{
    /// <summary>Tokenized representation of a sensitive value, like a credit card number</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>Provider or method that generated the token</summary>
    [JsonProperty("provider")]
    public string? Provider { get; set; }

    /// <summary>Type of token as defined by the provider</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
