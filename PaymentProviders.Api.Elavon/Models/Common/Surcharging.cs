using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class Surcharging
{
    /// <summary>Surcharging is allowed</summary>
    [JsonProperty("isEnabled")]
    public bool? IsEnabled { get; set; }

    /// <summary>Surcharging rate percentage. A value of 0.0399 means 3.99%</summary>
    [JsonProperty("rate")]
    public string? Rate { get; set; }
}
