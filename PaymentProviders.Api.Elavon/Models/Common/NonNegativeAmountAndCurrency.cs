using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>NonNegativeAmountAndCurrency</summary>
public class NonNegativeAmountAndCurrency
{
    /// <summary>Amount</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>ISO 4217 three letter currency code</summary>
    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }
}
