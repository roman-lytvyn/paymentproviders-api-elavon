using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class BatchResponse
{
    /// <summary>Collection of responses for individual batch requests.</summary>
    [JsonProperty("responses")]
    public List<BatchResponseItem>? Responses { get; set; }
}
