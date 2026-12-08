using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Information about a merchant</summary>
public class Merchant
{
    /// <summary>Merchant Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Merchant Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Short eight-character unique identifier assigned by server.</summary>
    [JsonProperty("shortId")]
    public string? ShortId { get; set; }

    /// <summary>Legal name under which the merchant operates</summary>
    [JsonProperty("legalName")]
    public string? LegalName { get; set; }

    /// <summary>Friendly name assigned to the merchant</summary>
    [JsonProperty("friendlyName")]
    public string? FriendlyName { get; set; }

    /// <summary>Regions in which the merchant operates, NA/EU The region associated with the resource. Values are returned by the API in uppercase. Clients must treat enum values as case-sensitive.</summary>
    /// <seealso cref="Region"/>
    [JsonProperty("regions")]
    public List<string>? Regions { get; set; }

    /// <summary>Is this a demo merchant for evaluation purposes only? Demo merchants do not interact with processors or issuers. No funds will ever be transferred</summary>
    [JsonProperty("isDemo")]
    public bool? IsDemo { get; set; }
}
