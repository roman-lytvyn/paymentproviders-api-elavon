using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Deferred Apple Tap to Pay transaction data</summary>
public class DeferredAppleTapToPayTransactionData
{
    /// <summary>general card data</summary>
    [JsonProperty("generalCardData")]
    public string? GeneralCardData { get; set; }

    /// <summary>Transaction signature</summary>
    [JsonProperty("signature")]
    public string? Signature { get; set; }
}
