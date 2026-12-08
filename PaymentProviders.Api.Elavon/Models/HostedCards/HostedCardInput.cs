using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>(Create) a single-use card for payment.</summary>
public class HostedCardInput
{
    /// <summary>Card Details</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>If true, verify Card.</summary>
    [JsonProperty("doVerify")]
    public bool? DoVerify { get; set; }

    /// <summary>Optional reference provided by the merchant.</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
