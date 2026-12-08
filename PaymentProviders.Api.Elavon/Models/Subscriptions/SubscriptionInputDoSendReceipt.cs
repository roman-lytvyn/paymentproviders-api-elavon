namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Send receipt to shopper's email address. The default value is 'DEFAULT', which will use the merchant setting for sending receipts for recurring sales</summary>
public static class SubscriptionInputDoSendReceipt
{
    public const string True = "true";

    public const string False = "false";

    public const string Default = "DEFAULT";
}
