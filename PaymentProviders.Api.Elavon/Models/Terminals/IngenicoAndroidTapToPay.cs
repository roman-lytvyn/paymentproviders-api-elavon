using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Ingenico Android Tap to Pay configuration.</summary>
public class IngenicoAndroidTapToPay
{
    /// <summary>Indicates whether Ingenico Android Tap to Pay is enabled.</summary>
    [JsonProperty("isEnabled")]
    public bool? IsEnabled { get; set; }

    /// <summary>Ingenico Android Tap to Pay kernel configuration.</summary>
    [JsonProperty("kernelConfigId")]
    public string? KernelConfigId { get; set; }
}
