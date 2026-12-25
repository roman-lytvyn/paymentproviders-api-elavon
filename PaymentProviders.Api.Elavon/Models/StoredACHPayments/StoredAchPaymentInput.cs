using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>An ACH payment that is stored for a Shopper and may be used for recurring payments.</summary>
public class StoredAchPaymentInput
{
    /// <summary>Shopper Resource URL</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>HostedAchPayment from which to initialize this StoredAchPayment</summary>
    [JsonProperty("hostedAchPayment")]
    public string? HostedAchPayment { get; set; }

    /// <summary>ACH payment details.</summary>
    [JsonProperty("achPayment")]
    public AchPayment? AchPayment { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
