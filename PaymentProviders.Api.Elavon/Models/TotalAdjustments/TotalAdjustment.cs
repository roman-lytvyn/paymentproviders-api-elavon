using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>An adjustment to the total and/or tip of an existing transaction. Check the 'isAuthorized' field to see whether or not the adjustment was authorized. If not authorized, check the 'failures' array to determine why.</summary>
public class TotalAdjustment
{
    /// <summary>TotalAdjustment Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>TotalAdjustment Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Transaction Resource URL, suppressed when a public API key is used</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>The cumulative new total amount.</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>The positive or negative adjustment to the prior authorized amount.</summary>
    [JsonProperty("totalAdjustment")]
    public AmountAndCurrency? TotalAdjustmentValue { get; set; }

    /// <summary>The cumulative new total in the card issuer's currency.</summary>
    [JsonProperty("issuerTotal")]
    public PositiveAmountAndCurrency? IssuerTotal { get; set; }

    /// <summary>The positive or negative adjustment to the prior authorized amount in the card issuer's currency.</summary>
    [JsonProperty("issuerTotalAdjustment")]
    public AmountAndCurrency? IssuerTotalAdjustment { get; set; }

    /// <summary>Latest authorization values before this adjustment.</summary>
    [JsonProperty("previousAuthorization")]
    public PreviousAuthorization? PreviousAuthorization { get; set; }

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

    /// <summary>Surcharge information if totalAdjustmentSurchargeAdvice was created for the adjustment</summary>
    [JsonProperty("totalAdjustmentSurcharge")]
    public TotalAdjustmentSurcharge? TotalAdjustmentSurcharge { get; set; }

    /// <summary>Information related to lodging market segment.</summary>
    [JsonProperty("lodging")]
    public Lodging? Lodging { get; set; }

    /// <summary>Reference assigned by the processor</summary>
    [JsonProperty("processorReference")]
    public string? ProcessorReference { get; set; }

    /// <summary>Reference assigned by the processor</summary>
    [JsonProperty("issuerReference")]
    public string? IssuerReference { get; set; }

    /// <summary>Reference assigned by the card scheme.</summary>
    [JsonProperty("schemeReference")]
    public string? SchemeReference { get; set; }

    /// <summary>If false, authorize only; if true (default), authorize and capture funds for settlement.</summary>
    [JsonProperty("doCapture")]
    public bool? DoCapture { get; set; }

    /// <summary>Transaction is authorized?</summary>
    [JsonProperty("isAuthorized")]
    public bool? IsAuthorized { get; set; }

    /// <summary>Authorization code</summary>
    [JsonProperty("authorizationCode")]
    public string? AuthorizationCode { get; set; }

    /// <summary>Issuer response code</summary>
    [JsonProperty("issuerResponseCode")]
    public string? IssuerResponseCode { get; set; }

    /// <summary>Raw response data from the processor.</summary>
    [JsonProperty("rawProcessorResponseInfo")]
    public RawProcessorResponseInfo? RawProcessorResponseInfo { get; set; }

    /// <summary>Client reference</summary>
    [JsonProperty("clientReference")]
    public string? ClientReference { get; set; }

    /// <summary>Failure details, if the transaction was not authorized</summary>
    [JsonProperty("failures")]
    public List<Failure>? Failures { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
