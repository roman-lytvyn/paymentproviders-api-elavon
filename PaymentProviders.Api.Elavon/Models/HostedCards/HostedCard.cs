using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>(Update / Retrieve) A single-use card for payment.</summary>
public class HostedCard
{
    /// <summary>HostedCard Resource URL (self link).</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>HostedCard Resource ID assigned by server.</summary>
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

    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Card Details</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>If true, verify Card</summary>
    [JsonProperty("doVerify")]
    public bool? DoVerify { get; set; }

    /// <summary>Verification results if doVerify was true</summary>
    [JsonProperty("verificationResults")]
    public VerificationResults? VerificationResults { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
