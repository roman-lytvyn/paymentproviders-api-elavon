using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Android Tap to Pay configuration.</summary>
public class TerminalAndroidTapToPay
{
    /// <summary>Ingenico Android Tap to Pay configuration.</summary>
    [JsonProperty("ingenico")]
    public IngenicoAndroidTapToPay? Ingenico { get; set; }
}
