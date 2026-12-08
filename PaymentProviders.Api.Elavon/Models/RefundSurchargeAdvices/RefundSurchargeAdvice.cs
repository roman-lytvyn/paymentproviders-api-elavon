using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A refund surcharge advice calculates the amount of refundable surcharge and provides an adjusted refund transaction amount using the previous surcharge advice and the original parent transaction.</summary>
public class RefundSurchargeAdvice
{
    /// <summary>RefundSurchargeAdvice Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>RefundSurchargeAdvice Resource ID assigned by server.</summary>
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

    /// <summary>Transaction Resource URL of the parent transaction for surcharge.</summary>
    [JsonProperty("parentTransaction")]
    public string? ParentTransaction { get; set; }

    /// <summary>The refund total excluding the surcharge amount. A value for partial refund can be specified.</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>The merchant's surcharge rate. A value of 0.035 means 3.5%.</summary>
    [JsonProperty("surchargeRate")]
    public string? SurchargeRate { get; set; }

    /// <summary>The calculated surcharge total. This value is prorated based on the total amount to be refunded.</summary>
    [JsonProperty("surchargeTotal")]
    public PositiveAmountAndCurrency? SurchargeTotal { get; set; }

    /// <summary>The adjusted total refund including the calculated surcharge. The calculated surcharge is prorated based on the total amount to be refunded.</summary>
    [JsonProperty("adjustedTotal")]
    public PositiveAmountAndCurrency? AdjustedTotal { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
