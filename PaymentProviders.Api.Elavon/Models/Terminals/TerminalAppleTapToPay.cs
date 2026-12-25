using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class TerminalAppleTapToPay
{
    /// <summary>Is Apple Tap to Pay enabled?</summary>
    [JsonProperty("isEnabled")]
    public bool? IsEnabled { get; set; }

    /// <summary>Terminal profile ID</summary>
    [JsonProperty("terminalProfileId")]
    public string? TerminalProfileId { get; set; }
}
