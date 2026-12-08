using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Card details (updatable fields only)</summary>
public class StoredCardUpdateCard
{
    /// <summary>Cardholder's full name</summary>
    [JsonProperty("holderName")]
    public string? HolderName { get; set; }

    /// <summary>Card's expiration month</summary>
    [JsonProperty("expirationMonth")]
    public long? ExpirationMonth { get; set; }

    /// <summary>Card's expiration year</summary>
    [JsonProperty("expirationYear")]
    public long? ExpirationYear { get; set; }

    /// <summary>Cardholder's billing contact details</summary>
    [JsonProperty("billTo")]
    public Contact? BillTo { get; set; }

    /// <summary>Card's security code / CVC / CVV / CVD / CID, 3 or 4 digits. Not returned and ignored if provided with a StoredCard.</summary>
    [JsonProperty("securityCode")]
    public string? SecurityCode { get; set; }
}
