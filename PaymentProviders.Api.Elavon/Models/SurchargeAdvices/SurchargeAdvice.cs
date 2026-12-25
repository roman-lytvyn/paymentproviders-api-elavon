using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A surcharge advice calculates the amount of available surcharge and provides an adjusted transaction total for specific personal account numbers or stored cards.</summary>
public class SurchargeAdvice
{
    /// <summary>SurchargeAdvice Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>SurchargeAdvice Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp.</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Expiration timestamp.</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ProcessorAccount Resource URL</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }

    /// <summary>Hsm Card Resource URL</summary>
    [JsonProperty("hsmCard")]
    public string? HsmCard { get; set; }

    /// <summary>GooglePayPayment used to create a surcharge advice for a transaction.</summary>
    [JsonProperty("googlePayPayment")]
    public string? GooglePayPayment { get; set; }

    /// <summary>ApplePayPayment used to create a surcharge advice for a transaction.</summary>
    [JsonProperty("applePayPayment")]
    public string? ApplePayPayment { get; set; }

    /// <summary>PazePayment used to create a surcharge advice for a transaction.</summary>
    [JsonProperty("pazePayment")]
    public string? PazePayment { get; set; }

    /// <summary>Tokenized value</summary>
    [JsonProperty("panToken")]
    public ValueToken? PanToken { get; set; }

    /// <summary>Masked card number.</summary>
    [JsonProperty("maskedNumber")]
    public string? MaskedNumber { get; set; }

    /// <summary>Last 4 digits of a card number.</summary>
    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    /// <summary>Issuer/Bank identification number / IIN / BIN.</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>Personal account number (PAN) fingerprint.</summary>
    [JsonProperty("panFingerprint")]
    public string? PanFingerprint { get; set; }

    /// <summary>The transaction total excluding the surcharge amount.</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>The merchant's surcharge rate. A value of 0.035 means 3.5%.</summary>
    [JsonProperty("surchargeRate")]
    public string? SurchargeRate { get; set; }

    /// <summary>The calculated surcharge total.</summary>
    [JsonProperty("surchargeTotal")]
    public PositiveAmountAndCurrency? SurchargeTotal { get; set; }

    /// <summary>The adjusted total including the calculated surcharge.</summary>
    [JsonProperty("adjustedTotal")]
    public PositiveAmountAndCurrency? AdjustedTotal { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
