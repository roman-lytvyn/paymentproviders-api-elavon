using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Information related to account fund transfers.</summary>
public class FundsTransfer
{
    /// <summary>Funding source description</summary>
    /// <seealso cref="FundingSource"/>
    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }

    /// <summary>Funding purpose</summary>
    /// <seealso cref="FundingPurpose"/>
    [JsonProperty("fundingPurpose")]
    public string? FundingPurpose { get; set; }

    /// <summary>Original credit transaction type</summary>
    /// <seealso cref="OriginalCreditTransactionType"/>
    [JsonProperty("originalCreditTransactionType")]
    public string? OriginalCreditTransactionType { get; set; }

    /// <summary>Funding transaction type</summary>
    /// <seealso cref="FundingTransactionType"/>
    [JsonProperty("fundingTransactionType")]
    public string? FundingTransactionType { get; set; }

    /// <summary>Sender contact details</summary>
    [JsonProperty("sender")]
    public Dictionary<string, dynamic>? Sender { get; set; }

    /// <summary>Receiver contact details</summary>
    [JsonProperty("receiver")]
    public Dictionary<string, dynamic>? Receiver { get; set; }

    /// <summary>Funding reference number</summary>
    [JsonProperty("fundingReferenceNumber")]
    public string? FundingReferenceNumber { get; set; }
}
