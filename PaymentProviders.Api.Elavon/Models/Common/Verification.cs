namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Credit card holder name result</summary>
public static class Verification
{
    public const string Matched = "matched";

    public const string Unmatched = "unmatched";

    public const string Unprovided = "unprovided";

    public const string Unsupported = "unsupported";

    public const string Unavailable = "unavailable";

    public const string Unknown = "unknown";
}
