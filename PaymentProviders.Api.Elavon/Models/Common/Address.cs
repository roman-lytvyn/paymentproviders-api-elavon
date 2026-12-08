using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Address</summary>
public class Address
{
    /// <summary>Street line 1</summary>
    [JsonProperty("street1")]
    public string? Street1 { get; set; }

    /// <summary>Street line 2</summary>
    [JsonProperty("street2")]
    public string? Street2 { get; set; }

    /// <summary>Locality/Town/City</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>State/Province/Region</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>Zip/Postal code</summary>
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    /// <summary>ISO 3166-1 Alpha-3 country code, a three-letter country code that represents countries, dependent territories, and special areas of geographical interest</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }
}
