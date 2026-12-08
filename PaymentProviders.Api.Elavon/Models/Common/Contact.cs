using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Contact details</summary>
public class Contact
{
    /// <summary>Cardholder's full name</summary>
    [JsonProperty("fullName")]
    public string? FullName { get; set; }

    /// <summary>Cardholder's company</summary>
    [JsonProperty("company")]
    public string? Company { get; set; }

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

    /// <summary>Zip/Postal code; Required for UK Merchants</summary>
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    /// <summary>ISO 3166-1 Alpha-3 country code, a three-letter country code that represents countries, dependent territories, and special areas of geographical interest</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    /// <summary>Cardholder's primary phone</summary>
    [JsonProperty("primaryPhone")]
    public string? PrimaryPhone { get; set; }

    /// <summary>Cardholder's alternate phone</summary>
    [JsonProperty("alternatePhone")]
    public string? AlternatePhone { get; set; }

    /// <summary>Cardholder's fax number</summary>
    [JsonProperty("fax")]
    public string? Fax { get; set; }

    /// <summary>Cardholder's email address</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }
}
