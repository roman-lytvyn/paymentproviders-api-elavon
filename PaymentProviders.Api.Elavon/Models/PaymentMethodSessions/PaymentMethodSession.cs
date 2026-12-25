using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A payment session securely collects payment details from the shopper using our hosted payment page and sends them directly to our platform, allowing the merchant to minimize PCI DSS scope.</summary>
public class PaymentMethodSession
{
    /// <summary>PaymentMethodLink Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Unique identifier assigned by server</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>An expiration timestamp.</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Account Resource URL. Defaults to merchant.</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>URL to that shoppers wil use.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Payment Method Link Resource URL.</summary>
    [JsonProperty("paymentMethodLink")]
    public string? PaymentMethodLink { get; set; }

    /// <summary>StoredCard Resource URL</summary>
    [JsonProperty("storedCard")]
    public string? StoredCard { get; set; }

    /// <summary>Stored ach payment selected by the shopper from their wallet displayed in HPP</summary>
    [JsonProperty("storedAchPayment")]
    public StoredAchPayment? StoredAchPayment { get; set; }

    /// <summary>Shopper Resource URL</summary>
    [JsonProperty("shopper")]
    public string? Shopper { get; set; }

    /// <summary>Additional data only needed for 3-D Secure version 2 processing.</summary>
    [JsonProperty("threeDSecure")]
    public ThreeDSecure? ThreeDSecure { get; set; }

    /// <summary>Billing contact details to be used by default for the hosted card</summary>
    [JsonProperty("billTo")]
    public Contact? BillTo { get; set; }

    /// <summary>Indicates the type of hosted payments page for the payment session, defaults to fullPageRedirect.</summary>
    /// <seealso cref="HppType"/>
    [JsonProperty("hppType")]
    public string? HppType { get; set; }

    /// <summary>URL to redirect to after payment details are collected</summary>
    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    /// <summary>URL to redirect to if shopper cancels</summary>
    [JsonProperty("cancelUrl")]
    public string? CancelUrl { get; set; }

    /// <summary>Origin where the HPP will be embedded. Required if using the lightbox.</summary>
    [JsonProperty("originUrl")]
    public string? OriginUrl { get; set; }

    /// <summary>Default IETF language tag, a tag that represents language names and countries, to be used in the Hosted Payment Page, such as en-GB meaning 'English (Great Britain)'.</summary>
    [JsonProperty("defaultLanguageTag")]
    public string? DefaultLanguageTag { get; set; }

    /// <summary>The IETF language tag optionally chosen by the shopper in the Hosted Payment Page, which may vary from the defaultLanguageTag.</summary>
    [JsonProperty("shopperLanguageTag")]
    public string? ShopperLanguageTag { get; set; }

    /// <summary>Determines whether or not the HPP will perform 3-D secure validation</summary>
    [JsonProperty("doThreeDSecure")]
    public bool? DoThreeDSecure { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
