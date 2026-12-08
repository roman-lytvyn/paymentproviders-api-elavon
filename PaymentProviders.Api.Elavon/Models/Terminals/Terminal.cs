using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Information about the terminal</summary>
public class Terminal
{
    /// <summary>Unique identifier assigned to the terminal.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Merchant Resource URL, suppressed when a public API key is used</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ProcessorAccount Resource URL</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }

    /// <summary>Reference assigned by the processor.</summary>
    [JsonProperty("processorReference")]
    public string? ProcessorReference { get; set; }

    /// <summary>Terminal Type, HARDWARE or SOFTWARE.</summary>
    /// <seealso cref="TerminalType"/>
    [JsonProperty("terminalType")]
    public string? TerminalType { get; set; }

    /// <summary>Terminal serial number</summary>
    [JsonProperty("serialNumber")]
    public string? SerialNumber { get; set; }

    /// <summary>Most recent date host updated their Emv Keys</summary>
    [JsonProperty("hostLastUpdatedEmvKeysAt")]
    public string? HostLastUpdatedEmvKeysAt { get; set; }

    /// <summary>Terminal provision timestamp</summary>
    [JsonProperty("provisionedAt")]
    public string? ProvisionedAt { get; set; }

    /// <summary>Terminal last transaction timestamp</summary>
    [JsonProperty("transactedAt")]
    public string? TransactedAt { get; set; }

    /// <summary>Apple Tap to Pay configuration</summary>
    [JsonProperty("appleTapToPay")]
    public TerminalAppleTapToPay? AppleTapToPay { get; set; }

    /// <summary>Android Tap to Pay configuration</summary>
    [JsonProperty("androidTapToPay")]
    public TerminalAndroidTapToPay? AndroidTapToPay { get; set; }
}
