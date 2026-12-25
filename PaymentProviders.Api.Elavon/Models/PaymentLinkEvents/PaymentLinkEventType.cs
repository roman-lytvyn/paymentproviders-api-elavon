namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Type of event. You can only create payment link events with the 'reminderSent' type.</summary>
public static class PaymentLinkEventType
{
    public const string Payment = "payment";

    public const string ReminderSent = "reminderSent";

    public const string Unknown = "unknown";
}
