using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A single-use ACH payment token.</summary>
public class HostedAchPayment
{
    /// <summary>HostedAchPayment Resource URL (self link).</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>HostedAchPayment Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp.</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Expiration timestamp.</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Merchant Resource URL. Suppressed when using a public API key.</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ACH Payment details</summary>
    [JsonProperty("achPayment")]
    public AchPayment? AchPayment { get; set; }

    /// <summary>Optional reference provided by the merchant.</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
