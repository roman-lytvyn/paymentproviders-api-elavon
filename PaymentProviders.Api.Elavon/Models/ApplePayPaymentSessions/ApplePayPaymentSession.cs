using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Contains the elements necessary for initiating a transaction with Apple. The Apple Pay payment session is returned after validation of the supplied fields.</summary>
public class ApplePayPaymentSession
{
    /// <summary>Merchant Resource URL (self link), suppressed when a public API key is used</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>DBA name of the store.</summary>
    [JsonProperty("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>Fully qualified domain name that has been registered with Apple. It does not include the protocol (e.g., http, https).</summary>
    [JsonProperty("initiativeContext")]
    public string? InitiativeContext { get; set; }

    /// <summary>Apple Pay payment session object.</summary>
    [JsonProperty("paymentSession")]
    public string? PaymentSession { get; set; }
}
