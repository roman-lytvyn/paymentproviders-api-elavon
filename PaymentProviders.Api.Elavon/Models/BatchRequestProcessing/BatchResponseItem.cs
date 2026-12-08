using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class BatchResponseItem
{
    /// <summary>Correlation identifier matching the request id.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>HTTP status code returned for the individual request.</summary>
    [JsonProperty("status")]
    public long? Status { get; set; }

    /// <summary>Response headers</summary>
    [JsonProperty("headers")]
    public Dictionary<string, string>? Headers { get; set; }

    /// <summary>response body returned for the individual request.</summary>
    [JsonProperty("body")]
    public Dictionary<string, dynamic>? Body { get; set; }
}
