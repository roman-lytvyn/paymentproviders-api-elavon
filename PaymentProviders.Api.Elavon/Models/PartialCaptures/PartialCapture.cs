using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A request to capture and settle the total of an existing transaction. Check the state field to determine capture progress.</summary>
public class PartialCapture
{
    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Transaction Resource URL</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>The amount to capture and settle.</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>Sales tax.</summary>
    [JsonProperty("salesTax")]
    public NonNegativeAmountAndCurrency? SalesTax { get; set; }

    /// <summary>Tip.</summary>
    [JsonProperty("tip")]
    public NonNegativeAmountAndCurrency? Tip { get; set; }

    /// <summary>The partial capture total in the card issuer's currency.</summary>
    [JsonProperty("issuerTotal")]
    public PositiveAmountAndCurrency? IssuerTotal { get; set; }

    /// <summary>Surcharge information if surchargeAdvice was created for the transaction.</summary>
    [JsonProperty("surcharge")]
    public PartialCaptureSurcharge? Surcharge { get; set; }

    /// <summary>Client reference.</summary>
    [JsonProperty("clientReference")]
    public string? ClientReference { get; set; }

    /// <summary>Indicates whether this is the final partial capture. When true, any remaining authorized amount may be reversed.</summary>
    [JsonProperty("isFinal")]
    public bool? IsFinal { get; set; }

    /// <summary>Expected number of captures, if known.</summary>
    [JsonProperty("expectedCount")]
    public long? ExpectedCount { get; set; }

    /// <summary>Optional reference provided by the merchant, an invoice perhaps.</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }

    /// <summary>Current state.</summary>
    /// <seealso cref="PartialCaptureState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Batch settled in.</summary>
    [JsonProperty("batch")]
    public string? Batch { get; set; }

    /// <summary>Processor batch reference capture is settled in.</summary>
    [JsonProperty("processorBatchReference")]
    public string? ProcessorBatchReference { get; set; }

    /// <summary>History</summary>
    [JsonProperty("history")]
    public List<HistoryEntry>? History { get; set; }

    /// <summary>Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp.</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp.</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }
}
