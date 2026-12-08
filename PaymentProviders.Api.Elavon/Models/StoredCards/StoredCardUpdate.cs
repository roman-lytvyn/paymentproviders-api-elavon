using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Fields allowed for updating a Stored Card.</summary>
public class StoredCardUpdate
{
    /// <summary>Card details (updatable fields only)</summary>
    [JsonProperty("card")]
    public StoredCardUpdateCard? Card { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public dynamic? CustomFields { get; set; }
}
