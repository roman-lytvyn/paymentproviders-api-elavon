namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Indicates how the terminal verified the customer.</summary>
public static class CardholderVerificationMethod
{
    public const string NoCvmPerformed = "noCvmPerformed";

    public const string Pin = "pin";

    public const string Signature = "signature";

    public const string NoCvm = "noCvm";
}
