using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A surcharge advice provides a transaction total including any available surcharging on specific personal account numbers or stored cards.</summary>
public class TotalAdjustmentSurchargeAdvice
{
    /// <summary>TotalAdjustmentSurchargeAdvice Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>TotalAdjustmentSurchargeAdvice Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Expiration timestamp</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Transaction Resource URL</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>Transaction total</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>The positive or negative adjustment to the prior authorized amount.</summary>
    [JsonProperty("totalAdjustment")]
    public AmountAndCurrency? TotalAdjustment { get; set; }

    /// <summary>The merchant's surcharge rate</summary>
    [JsonProperty("surchargeRate")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? SurchargeRate { get; set; }

    /// <summary>The calculated surcharge total</summary>
    [JsonProperty("surchargeTotal")]
    public PositiveAmountAndCurrency? SurchargeTotal { get; set; }

    /// <summary>Transaction total</summary>
    [JsonProperty("adjustedTotalAdjustment")]
    public PositiveAmountAndCurrency? AdjustedTotalAdjustment { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
