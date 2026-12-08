using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class EmvKeys
{
    /// <summary>Client's date of last key update</summary>
    [JsonProperty("clientLastUpdatedAt")]
    public string? ClientLastUpdatedAt { get; set; }

    /// <summary>Host's date of last key update</summary>
    [JsonProperty("hostLastUpdatedAt")]
    public string? HostLastUpdatedAt { get; set; }

    /// <summary>True / False / Unknown</summary>
    /// <seealso cref="TrueFalseOrUnknown"/>
    [JsonProperty("isUpdateNeeded")]
    public string? IsUpdateNeeded { get; set; }
}
