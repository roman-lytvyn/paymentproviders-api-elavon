namespace PaymentProviders.Api.Elavon.Models;

/// <summary>State of a batch</summary>
public static class BatchState
{
    public const string Submitted = "submitted";

    public const string Settled = "settled";

    public const string Rejected = "rejected";

    public const string Failed = "failed";

    public const string Unknown = "unknown";
}
