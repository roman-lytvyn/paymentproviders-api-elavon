using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A single-use card. This captures all payment details so they may be subsequently referenced in a transaction. This resource is recommended for a card present integration.</summary>
public class HsmCard
{
    /// <summary>Unique identifier assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ProcessorAccount Resource URL</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }

    /// <summary>Terminal Resource URL</summary>
    [JsonProperty("terminal")]
    public string? Terminal { get; set; }

    /// <summary>Card Details</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <seealso cref="AccountEntryMode"/>
    [JsonProperty("accountEntryMode")]
    public string? AccountEntryMode { get; set; }

    /// <summary>Information when using a hardware terminal.</summary>
    [JsonProperty("deviceInteraction")]
    public DeviceInteraction? DeviceInteraction { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
