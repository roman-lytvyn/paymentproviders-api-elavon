using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Contains the elements necessary for initiating a transaction with Apple. The Apple Pay payment session is returned after validation of the supplied fields.</summary>
public class ApplePayPaymentSessionInput
{
    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Fully qualified domain name that has been registered with Apple. It does not include the protocol (e.g., http, https).</summary>
    [JsonProperty("initiativeContext")]
    public string? InitiativeContext { get; set; }
}
