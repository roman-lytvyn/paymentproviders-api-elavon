using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>List of PanTokens</summary>
public class ListOfPanTokens
{
    /// <summary>List of PanTokens</summary>
    [JsonProperty("items")]
    public List<PanToken>? Items { get; set; }
}
