using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A link containing a URL that may be provided to shoppers in order to capture payment method using the HPP without requiring a transaction.</summary>
public class PaymentMethodLink
{
    /// <summary>PaymentMethodLink Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Unique identifier assigned by server</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Merchant Resource URL,d</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Account Resource URL, defaults to Merchant</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>URL to send to shoppers</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>URL to redirect to after payment details are collected</summary>
    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>An expiration timestamp.</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Cancellation timestamp</summary>
    [JsonProperty("cancelledAt")]
    public string? CancelledAt { get; set; }

    /// <summary>Who or what cancelled the payment link?</summary>
    [JsonProperty("cancelledBy")]
    public string? CancelledBy { get; set; }

    /// <summary>Cancel payment link. Defaults to false.</summary>
    [JsonProperty("doCancel")]
    public bool? DoCancel { get; set; }

    /// <summary>Description of the payment.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Shopper Resource URL. Unique identifier of Shopper's information.</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>The status of the paymentMethodLink.</summary>
    /// <seealso cref="PaymentLinkStatus"/>
    [JsonProperty("status")]
    public List<string>? Status { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
