using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class PartialAuthorization
{
    /// <summary>Caller will allow a partial amount of the transaction total to be authorized</summary>
    [JsonProperty("isPartiallyAuthorizable")]
    public bool? IsPartiallyAuthorizable { get; set; }

    /// <summary>Processor only authorized a portion of the requested total</summary>
    [JsonProperty("isPartiallyAuthorized")]
    public bool? IsPartiallyAuthorized { get; set; }

    /// <summary>Amount processor authorized</summary>
    [JsonProperty("totalRequested")]
    public PositiveAmountAndCurrency? TotalRequested { get; set; }

    /// <summary>The total requested minus the total authorized</summary>
    [JsonProperty("totalRemaining")]
    public PositiveAmountAndCurrency? TotalRemaining { get; set; }
}
