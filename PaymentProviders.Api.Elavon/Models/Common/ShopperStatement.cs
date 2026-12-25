using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Shopper Statement</summary>
public class ShopperStatement
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }
}
