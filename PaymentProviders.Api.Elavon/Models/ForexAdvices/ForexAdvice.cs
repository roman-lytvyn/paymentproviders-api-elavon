using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Foreign exchange conversion.</summary>
public class ForexAdvice
{
    /// <summary>ForexAdvice Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>ForexAdvice Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp.</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Expiration timestamp.</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Merchant Resource URL. Suppressed when using a public API key.</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ProcessorAccount Resource URL.</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }

    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>StoredCard Resource URL.</summary>
    [JsonProperty("storedCard")]
    public string? StoredCard { get; set; }

    /// <summary>HostedCard Resource URL.</summary>
    [JsonProperty("hostedCard")]
    public string? HostedCard { get; set; }

    /// <summary>HsmCard Resource URL.</summary>
    [JsonProperty("hsmCard")]
    public string? HsmCard { get; set; }

    /// <summary>Personal account number (PAN), not returned.</summary>
    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

    /// <summary>Cardholder's personal account number (PAN) token.</summary>
    [JsonProperty("panToken")]
    public ValueToken? PanToken { get; set; }

    /// <summary>Masked card number.</summary>
    [JsonProperty("maskedNumber")]
    public string? MaskedNumber { get; set; }

    /// <summary>Last 4 of a card number.</summary>
    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    /// <summary>Issuer/Bank identification number / IIN / BIN.</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>Issuing country</summary>
    [JsonProperty("issuingCountry")]
    public string? IssuingCountry { get; set; }

    /// <summary>Personal account number (PAN) fingerprint.</summary>
    [JsonProperty("panFingerprint")]
    public string? PanFingerprint { get; set; }

    /// <summary>Total in the source currency.</summary>
    [JsonProperty("total")]
    public AmountAndCurrency? Total { get; set; }

    /// <summary>Total in the target currency.</summary>
    [JsonProperty("issuerTotal")]
    public AmountAndCurrency? IssuerTotal { get; set; }

    /// <summary>The currency exchange rate (1 unit of total currency = 11.89 units of issuer currency).</summary>
    [JsonProperty("conversionRate")]
    public string? ConversionRate { get; set; }

    /// <summary>The markup percent. A value of 0.0399 means 3.99%.</summary>
    [JsonProperty("markupRate")]
    public string? MarkupRate { get; set; }

    /// <summary>Markup Rate Annotation</summary>
    /// <seealso cref="MarkupRateAnnotation"/>
    [JsonProperty("markupRateAnnotation")]
    public string? MarkupRateAnnotation { get; set; }

    /// <summary>Rate provider name</summary>
    [JsonProperty("rateProvideName")]
    public string? RateProvideName { get; set; }

    /// <summary>The type of interaction with the shopper that generated this payment session. - ecommerce : The shopper generated this transaction with an ecommerce interaction. - mailOrder : The shopper generated this transaction with a mail order. - telephoneOrder : The shopper generated this transaction with a telephone Order. - merchantInitiated : A merchant generated this transaction without shopper involvement. - inPerson : The shopper generated the transaction in-person with a physical payment method (e.g. POS terminal).</summary>
    /// <seealso cref="ShopperInteraction"/>
    [JsonProperty("shopperInteraction")]
    public string? ShopperInteraction { get; set; }

    /// <summary>Optional reference provided by the merchant.</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
