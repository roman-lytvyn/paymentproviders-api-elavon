using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>History Entry</summary>
public class HistoryEntry
{
    [JsonProperty("additionalProperties")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? AdditionalProperties { get; set; }
}
