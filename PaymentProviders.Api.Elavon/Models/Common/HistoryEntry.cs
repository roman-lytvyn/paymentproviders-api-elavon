using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>History Entry</summary>
public class HistoryEntry
{
    [JsonProperty("additionalProperties")]
    public Dictionary<string, dynamic>? AdditionalProperties { get; set; }
}
