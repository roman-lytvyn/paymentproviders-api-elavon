using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Information when using a hardware terminal.</summary>
public class DeviceInteraction
{
    [JsonProperty("emv")]
    public Emv? Emv { get; set; }

    /// <seealso cref="AccountEntryMode"/>
    [JsonProperty("accountEntryMode")]
    public string? AccountEntryMode { get; set; }

    /// <seealso cref="PosEntryCapability"/>
    [JsonProperty("posEntryCapabilities")]
    public string? PosEntryCapabilities { get; set; }

    [JsonProperty("isCardPresent")]
    public bool? IsCardPresent { get; set; }

    [JsonProperty("isAttendedTerminal")]
    public bool? IsAttendedTerminal { get; set; }

    /// <summary>Indicates how the terminal verified the customer.</summary>
    /// <seealso cref="CardholderVerificationMethod"/>
    [JsonProperty("cardholderVerificationMethod")]
    public string? CardholderVerificationMethod { get; set; }

    /// <seealso cref="CardholderVerificationCapability"/>
    [JsonProperty("cardholderVerificationCapabilities")]
    public string? CardholderVerificationCapabilities { get; set; }

    /// <seealso cref="PinLengthCapability"/>
    [JsonProperty("pinLengthCapability")]
    public string? PinLengthCapability { get; set; }

    /// <seealso cref="CardDataOutputCapability"/>
    [JsonProperty("cardDataOutputCapabilities")]
    public string? CardDataOutputCapabilities { get; set; }

    /// <seealso cref="TerminalOutputCapability"/>
    [JsonProperty("terminalOutputCapabilities")]
    public string? TerminalOutputCapabilities { get; set; }

    /// <summary>Indicates if terminal was unattended for soda machines, gas stations, etc</summary>
    /// <seealso cref="CardholderActivatedTerminalType"/>
    [JsonProperty("cardholderActivatedTerminalType")]
    public string? CardholderActivatedTerminalType { get; set; }

    /// <summary>Indicates attributes of the mobile device if it is used as a terminal.</summary>
    /// <seealso cref="MobilePosAcceptanceDeviceType"/>
    [JsonProperty("mobilePosAcceptanceDeviceType")]
    public string? MobilePosAcceptanceDeviceType { get; set; }

    /// <summary>Indicates type of softPOS solution.</summary>
    /// <seealso cref="SoftPos"/>
    [JsonProperty("softPos")]
    public string? SoftPos { get; set; }
}
