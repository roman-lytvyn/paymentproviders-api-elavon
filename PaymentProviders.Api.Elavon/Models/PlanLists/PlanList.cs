using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A Plan list associated with an account</summary>
public class PlanList
{
    /// <summary>PlanList Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>PlanList Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>Name</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Optional Description</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
