using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Auto-settle properties.</summary>
public class AutoSettleAt
{
    /// <summary>Time in 24-hour format. Must always be four digits (e.g., 2:00 is invalid; use 02:00).</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }

    /// <summary>Settlement time zone, specified by the IANA Time Zone Database name</summary>
    [JsonProperty("timeZoneId")]
    public string? TimeZoneId { get; set; }
}
