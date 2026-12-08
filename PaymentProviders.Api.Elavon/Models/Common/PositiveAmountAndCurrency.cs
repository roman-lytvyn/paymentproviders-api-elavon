using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A positive amount of currency</summary>
public class PositiveAmountAndCurrency
{
    /// <summary>Positive Currency amount. At most 9 integer digits and at most 4 fractional digits.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>ISO 4217 three-letter currency code, a three-letter code where the first two letters are the same as the code for the country name, while the third letter often corresponds to the first letter of the currency name (e.g. USD for US dollar, CHF for Swiss franc, etc.)</summary>
    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }
}
