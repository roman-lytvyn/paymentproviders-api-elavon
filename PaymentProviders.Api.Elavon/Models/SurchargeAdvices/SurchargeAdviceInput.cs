using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A surcharge advice calculates the amount of available surcharge and provides an adjusted transaction total for specific personal account numbers or stored cards. At least one of the following is required to create a surcharge advice request: storedCard, hostedCard, cardNumber, or panToken.</summary>
public class SurchargeAdviceInput
{
    /// <summary>Account Resource URL.</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>StoredCard Resource URL</summary>
    [JsonProperty("storedCard")]
    public string? StoredCard { get; set; }

    /// <summary>HostedCard Resource URL</summary>
    [JsonProperty("hostedCard")]
    public string? HostedCard { get; set; }

    /// <summary>Personal account number (PAN), not returned.</summary>
    [JsonProperty("cardNumber")]
    public string? CardNumber { get; set; }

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

    /// <summary>The transaction total excluding the surcharge amount.</summary>
    [JsonProperty("total")]
    public PositiveAmountAndCurrency? Total { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
