namespace PaymentProviders.Api.Elavon.Models;

public static class CardholderVerificationCapability
{
    public const string PinEncipheredOnline = "pinEncipheredOnline";

    public const string PinEncipheredOffline = "pinEncipheredOffline";

    public const string PinPlaintextOffline = "pinPlaintextOffline";

    public const string Signature = "signature";

    public const string NoCvm = "noCvm";
}
