using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Failure with code, target field and description</summary>
public class Failure
{
    /// <summary>Failure code</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>Description of the failure; intended for the developer</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Field, if failure is linked to a specific field</summary>
    [JsonProperty("field")]
    public string? Field { get; set; }
}
