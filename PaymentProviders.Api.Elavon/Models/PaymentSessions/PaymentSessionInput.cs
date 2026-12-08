using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A payment session securely collects payment details from the shopper using our hosted payment page and sends them directly to our platform, allowing the merchant to minimize PCI DSS scope.</summary>
public class PaymentSessionInput
{
    /// <summary>Hosted payments page type indicates the type of hosted payments page for the payment session, defaults to fullPageRedirect</summary>
    /// <seealso cref="HppType"/>
    [JsonProperty("hppType")]
    public string? HppType { get; set; }
}
