using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class FraudDetection
{
    /// <summary>AFS/FSG Pay Defense transaction id</summary>
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    /// <summary>AFS/FSG Pay Defense transaction score</summary>
    [JsonProperty("score")]
    public long? Score { get; set; }

    /// <summary>AFS/FSG Pay Defense transaction action</summary>
    /// <seealso cref="FraudDetectionAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }
}
