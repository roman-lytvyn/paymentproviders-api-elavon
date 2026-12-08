using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class AppleTapToPay
{
    /// <summary>Device ID</summary>
    [JsonProperty("deviceId")]
    public string? DeviceId { get; set; }

    /// <summary>Reader ID</summary>
    [JsonProperty("readerId")]
    public string? ReaderId { get; set; }

    /// <summary>Terminal Profile ID</summary>
    [JsonProperty("terminalProfileId")]
    public string? TerminalProfileId { get; set; }

    /// <summary>Device Transaction ID</summary>
    [JsonProperty("deviceTransactionId")]
    public string? DeviceTransactionId { get; set; }

    /// <summary>Encrypted data</summary>
    [JsonProperty("encryptedData")]
    public string? EncryptedData { get; set; }

    /// <summary>Batch transaction details.</summary>
    [JsonProperty("deferredBatch")]
    public DeferredAppleTapToPayTransactionData? DeferredBatch { get; set; }
}
