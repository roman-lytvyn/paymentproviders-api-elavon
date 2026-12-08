namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Current state.</summary>
public static class PartialCaptureState
{
    public const string Authorized = "authorized";

    public const string Captured = "captured";

    public const string Settled = "settled";

    public const string Declined = "declined";

    public const string Unknown = "unknown";
}
