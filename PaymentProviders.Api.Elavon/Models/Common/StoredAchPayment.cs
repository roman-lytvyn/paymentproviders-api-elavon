using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>An ACH payment that is stored for a Shopper and may be used for recurring payments.</summary>
public class StoredAchPayment
{
    /// <summary>StoredAchPayment Resource URL (self link).</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>StoredAchPayment Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp.</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp.</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Deletion timestamp.</summary>
    [JsonProperty("deletedAt")]
    public string? DeletedAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Shopper Resource URL</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>ACH payment details. Only accountName can be updated.</summary>
    [JsonProperty("achPayment")]
    public AchPayment? AchPayment { get; set; }

    /// <summary>Payment method session</summary>
    [JsonProperty("paymentMethodSession")]
    public string? PaymentMethodSession { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
