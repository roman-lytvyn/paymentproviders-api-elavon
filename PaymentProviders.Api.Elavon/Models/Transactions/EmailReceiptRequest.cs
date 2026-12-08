using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A email receipt request for transaction. This provides a way for integrators to send a transaction email receipt after the transaction has been created and authorized.</summary>
public class EmailReceiptRequest
{
    /// <summary>Email address of the shopper, useful to provide a receipt</summary>
    [JsonProperty("shopperEmailAddress")]
    public string? ShopperEmailAddress { get; set; }
}
