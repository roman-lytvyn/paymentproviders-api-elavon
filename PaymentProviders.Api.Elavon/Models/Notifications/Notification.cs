using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A Notification provides details about potentially interesting events happening within our platform.</summary>
public class Notification
{
    /// <summary>Notification Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Notification Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>The type of event that triggered this notification</summary>
    /// <seealso cref="EventType"/>
    [JsonProperty("eventType")]
    public string? EventType { get; set; }

    /// <summary>The type resource affected, if applicable.</summary>
    /// <seealso cref="ResourceType"/>
    [JsonProperty("resourceType")]
    public string? ResourceType { get; set; }

    /// <summary>Resource URL of the affected resource</summary>
    [JsonProperty("resource")]
    public string? Resource { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }
}
