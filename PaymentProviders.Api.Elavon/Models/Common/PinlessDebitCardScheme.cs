using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class PinlessDebitCardScheme
{
    /// <summary>Card scheme</summary>
    /// <seealso cref="CardScheme"/>
    [JsonProperty("cardScheme")]
    public string? CardScheme { get; set; }

    /// <summary>Enable pinless debit.</summary>
    [JsonProperty("isEnabled")]
    public bool? IsEnabled { get; set; }

    /// <summary>Pinless debit threshold</summary>
    [JsonProperty("threshold")]
    public PositiveAmountAndCurrency? Threshold { get; set; }
}
