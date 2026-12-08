using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class PointOfInteraction
{
    /// <summary>Lane Number</summary>
    [JsonProperty("laneNumber")]
    public string? LaneNumber { get; set; }
}
