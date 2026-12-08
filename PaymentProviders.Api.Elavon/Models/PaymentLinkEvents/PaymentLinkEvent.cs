using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>An event for a payment link, such as making a payment or sending an email reminder.</summary>
public class PaymentLinkEvent
{
    /// <summary>PaymentLinkEvent Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>PaymentLinkEvent Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Merchant Resource URL. Suppressed when a public API key is used.</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>PaymentLink Resource URL</summary>
    [JsonProperty("paymentLink")]
    public string? PaymentLink { get; set; }

    /// <summary>Type of event. You can only create payment link events with the 'reminderSent' type.</summary>
    /// <seealso cref="PaymentLinkEventType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Creation timestamp.</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Who or what created the transaction? When created in Elavon's virtual terminal, this will be the email address of the currently logged in user. When created otherwise, the integrator may optionally provide any value that helps answer this question.</summary>
    [JsonProperty("createdBy")]
    public string? CreatedBy { get; set; }

    /// <summary>Transaction Resource URL, required if event type is 'payment'.</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>Shopper's email address, required if event type is 'reminderSent'.</summary>
    [JsonProperty("shopperEmailAddress")]
    public string? ShopperEmailAddress { get; set; }
}
