using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>An adjustment to the total and/or tip of an existing transaction. Check the 'isAuthorized' field to see whether or not the adjustment was authorized. If not authorized, check the 'failures' array to determine why.</summary>
public class TotalAdjustmentInput
{
    /// <summary>Transaction Resource URL, suppressed when a public API key is used</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>The cumulative new total amount.</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>The positive or negative adjustment to the prior authorized amount.</summary>
    [JsonProperty("totalAdjustment")]
    public AmountAndCurrency? TotalAdjustment { get; set; }

    /// <summary>The cumulative new sales tax.</summary>
    [JsonProperty("salesTax")]
    public NonNegativeAmountAndCurrency? SalesTax { get; set; }

    /// <summary>The positive or negative adjustment to the prior salesTax amount.</summary>
    [JsonProperty("salesTaxAdjustment")]
    public AmountAndCurrency? SalesTaxAdjustment { get; set; }

    /// <summary>Tip amount.</summary>
    [JsonProperty("tip")]
    public NonNegativeAmountAndCurrency? Tip { get; set; }

    /// <summary>The positive or negative adjustment to the prior tip amount.</summary>
    [JsonProperty("tipAdjustment")]
    public AmountAndCurrency? TipAdjustment { get; set; }

    /// <summary>Total Adjustment Surcharge Advice Resource URL</summary>
    [JsonProperty("totalAdjustmentSurchargeAdvice")]
    public string? TotalAdjustmentSurchargeAdvice { get; set; }

    /// <summary>Information related to lodging market segment.</summary>
    [JsonProperty("lodging")]
    public Lodging? Lodging { get; set; }

    /// <summary>If false, authorize only; if true (default), authorize and capture funds for settlement.</summary>
    [JsonProperty("doCapture")]
    public bool? DoCapture { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
