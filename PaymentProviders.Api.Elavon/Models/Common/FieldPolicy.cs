namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Field policy when type is 'sale' and deviceInteraction.accountEntryMode is 'keyEntered' and deviceInteraction.isCardPresent is 'true'</summary>
public static class FieldPolicy
{
    public const string Required = "required";

    public const string Recommended = "recommended";

    public const string Optional = "optional";

    public const string Prohibited = "prohibited";

    public const string DoNotPrompt = "doNotPrompt";
}
