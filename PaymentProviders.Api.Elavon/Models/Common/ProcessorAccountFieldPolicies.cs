using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class ProcessorAccountFieldPolicies
{
    /// <summary>Field policies for transaction</summary>
    [JsonProperty("transaction")]
    public ProcessorAccountTransactionFieldPolicies? Transaction { get; set; }
}
