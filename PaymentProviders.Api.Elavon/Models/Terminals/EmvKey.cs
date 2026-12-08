using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class EmvKey
{
    /// <summary>Registered Application Provider Identifier</summary>
    [JsonProperty("rid")]
    public string? Rid { get; set; }

    /// <summary>Index of the key within the RID</summary>
    [JsonProperty("index")]
    public string? Index { get; set; }

    /// <summary>Modulus component of the RSA public key</summary>
    [JsonProperty("modulus")]
    public string? Modulus { get; set; }

    /// <summary>Exponent component of the RSA public key</summary>
    [JsonProperty("exponent")]
    public string? Exponent { get; set; }

    /// <summary>A check value calculated on all parts of the Public Key</summary>
    [JsonProperty("checksum")]
    public string? Checksum { get; set; }
}
