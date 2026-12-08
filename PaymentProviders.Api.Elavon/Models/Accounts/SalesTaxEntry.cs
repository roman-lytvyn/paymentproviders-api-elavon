using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class SalesTaxEntry
{
    /// <summary>Sales tax is allowed</summary>
    [JsonProperty("isEnabled")]
    public bool? IsEnabled { get; set; }

    /// <summary>Method of sales tax entry</summary>
    /// <seealso cref="SalesTaxDefaultEntryMethod"/>
    [JsonProperty("defaultMethod")]
    public string? DefaultMethod { get; set; }

    /// <summary>Value of percentage tax</summary>
    [JsonProperty("defaultPercent")]
    public string? DefaultPercent { get; set; }
}
