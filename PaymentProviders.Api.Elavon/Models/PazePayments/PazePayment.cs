using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>This captures all the card information that is encrypted within a transaction that uses PAZE as a form of payment. This cannot be used in conjunction with an ApplePay payment or a GooglePay payment. It may also be used when creating a payment session. Pass in the encrypted PAZE string in the token variable and get the decrypted value in the form of a card object.</summary>
public class PazePayment
{
    /// <summary>PazePayment Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>PazePayment Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Expiration timestamp</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Merchant Resource URL, suppressed when a public API key is used</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ProcessorAccount Resource URL</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }

    /// <summary>Only the Contact billTo info can be provided alongside the token. This is optional, but it does provide a more complete response with the decrypted Google Pay payment info.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>An alphanumeric string returned from PAZE that refers to the current token and sessionId.</summary>
    [JsonProperty("payloadId")]
    public string? PayloadId { get; set; }

    /// <summary>An alphanumeric string returned from PAZE that refers to the current token and payloadId.</summary>
    [JsonProperty("sessionId")]
    public string? SessionId { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }

    /// <summary>Verification results (all fields except cryptogramSecurity will be unprovided always).</summary>
    [JsonProperty("verificationResults")]
    public VerificationResults? VerificationResults { get; set; }
}
