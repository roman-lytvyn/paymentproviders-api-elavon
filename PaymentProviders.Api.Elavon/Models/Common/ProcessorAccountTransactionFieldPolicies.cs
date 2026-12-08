using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class ProcessorAccountTransactionFieldPolicies
{
    /// <summary>Field policies for card.billTo.postalCode</summary>
    [JsonProperty("cardBillToPostalCode")]
    public ProcessorAccountTransactionPostalOrSecurityCodePolicies? CardBillToPostalCode { get; set; }

    /// <summary>Field policies for card.securityCode</summary>
    [JsonProperty("cardSecurityCode")]
    public ProcessorAccountTransactionPostalOrSecurityCodePolicies? CardSecurityCode { get; set; }
}
