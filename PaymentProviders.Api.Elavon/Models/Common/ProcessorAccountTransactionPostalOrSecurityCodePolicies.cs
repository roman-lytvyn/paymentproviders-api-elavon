using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class ProcessorAccountTransactionPostalOrSecurityCodePolicies
{
    /// <summary>Field policy when type is 'sale' and deviceInteraction.accountEntryMode is 'keyEntered' and deviceInteraction.isCardPresent is 'true'</summary>
    /// <seealso cref="FieldPolicy"/>
    [JsonProperty("whenTypeIsSaleAndAccountEntryModeIsKeyEnteredAndIsCardPresentIsTruePolicy")]
    public string? WhenTypeIsSaleAndAccountEntryModeIsKeyEnteredAndIsCardPresentIsTruePolicy { get; set; }

    /// <summary>Field policy when type is 'sale' and deviceInteraction.accountEntryMode is 'keyEntered' and deviceInteraction.isCardPresent is 'false'</summary>
    /// <seealso cref="FieldPolicy"/>
    [JsonProperty("whenTypeIsSaleAndAccountEntryModeIsKeyEnteredAndIsCardPresentIsFalsePolicy")]
    public string? WhenTypeIsSaleAndAccountEntryModeIsKeyEnteredAndIsCardPresentIsFalsePolicy { get; set; }
}
