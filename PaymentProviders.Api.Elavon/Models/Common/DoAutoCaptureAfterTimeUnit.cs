namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Time unit. Can only be "day" or "hour". Case insensitive (i.e. hOuR is still valid).</summary>
public static class DoAutoCaptureAfterTimeUnit
{
    public const string Hour = "hour";

    public const string Day = "day";
}
