using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A refund surcharge advice calculates the amount of refundable surcharge and provides an adjusted refund transaction amount using the previous surcharge advice and the original parent transaction.</summary>
public class RefundSurchargeAdviceInput
{
    /// <summary>Transaction Resource URL of the parent transaction for surcharge.</summary>
    [JsonProperty("parentTransaction")]
    public string? ParentTransaction { get; set; }

    /// <summary>The refund total excluding the surcharge amount. A value for partial refund can be specified.</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
