using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A Card that is stored for a Shopper and may be used for recurring payments</summary>
public class StoredCardInput
{
    /// <summary>Shopper Resource URL</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>HostedCard Resource URL The hosted card details to use when initializing this stored card.</summary>
    [JsonProperty("hostedCard")]
    public string? HostedCard { get; set; }

    /// <summary>Card details</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
