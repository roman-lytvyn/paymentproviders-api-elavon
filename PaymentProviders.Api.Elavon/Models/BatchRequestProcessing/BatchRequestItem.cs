using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Models;

public class BatchRequestItem
{
    /// <summary>Correlation identifier used to match responses to requests</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>HTTP method for the request.</summary>
    /// <seealso cref="BatchRequestItemMethod"/>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>Relative resource URL.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Optional request headers.</summary>
    [JsonProperty("headers")]
    public Dictionary<string, string>? Headers { get; set; }

    /// <summary>Optional request body.</summary>
    [JsonProperty("body")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Body { get; set; }
}
