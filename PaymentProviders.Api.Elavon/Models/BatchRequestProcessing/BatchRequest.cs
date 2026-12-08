using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Request containing one or more API requests to be processed as a batch.</summary>
public class BatchRequest
{
    /// <summary>Collection of requests to execute.</summary>
    [JsonProperty("requests")]
    public List<BatchRequestItem>? Requests { get; set; }
}
