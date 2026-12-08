using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class AppleTapToPayToken
{
    /// <summary>The card reader JWT token.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }
}
