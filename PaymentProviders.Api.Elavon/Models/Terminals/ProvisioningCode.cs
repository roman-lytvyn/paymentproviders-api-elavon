using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class ProvisioningCode
{
    /// <summary>Terminal Resource URL</summary>
    [JsonProperty("terminal")]
    public dynamic? Terminal { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Expires at</summary>
    [JsonProperty("expiresAt")]
    public string? ExpiresAt { get; set; }
}
