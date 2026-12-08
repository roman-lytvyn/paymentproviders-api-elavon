using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class PanToken
{
    /// <summary>Arbitrary reference provided by the caller</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Personal account number (PAN), not returned</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Tokenized value</summary>
    [JsonProperty("panToken")]
    public ValueToken? PanTokenValue { get; set; }

    /// <summary>true for successful conversion</summary>
    [JsonProperty("success")]
    public bool? Success { get; set; }

    /// <summary>Optional card expiration month. This should be set along with the card expiration year. If only one of the two fields is set, then a token is not created.</summary>
    [JsonProperty("cardExpirationMonth")]
    public long? CardExpirationMonth { get; set; }

    /// <summary>Optional card expiration year. This should be set along with the card expiration month. If only one of the two fields is set, then a token is not created. This must be a 4-digit year between 2000 and 2099, inclusive.</summary>
    [JsonProperty("cardExpirationYear")]
    public long? CardExpirationYear { get; set; }

    /// <summary>Account</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Processor account.</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }
}
