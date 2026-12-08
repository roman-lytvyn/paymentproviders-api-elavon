namespace PaymentProviders.Api.Elavon.Models;

/// <summary>The type resource affected, if applicable.</summary>
public static class ResourceType
{
    public const string Merchant = "merchant";

    public const string ProcessorAccount = "processorAccount";

    public const string Account = "account";

    public const string PlanList = "planList";

    public const string Order = "order";

    public const string PaymentLink = "paymentLink";

    public const string PaymentSession = "paymentSession";

    public const string HostedCard = "hostedCard";

    public const string StoredCard = "storedCard";

    public const string ForexAdvice = "forexAdvice";

    public const string Transaction = "transaction";

    public const string Batch = "batch";

    public const string Shopper = "shopper";

    public const string Plan = "plan";

    public const string Subscription = "subscription";

    public const string SurchargeAdvice = "surchargeAdvice";

    public const string RefundSurchargeAdvice = "refundSurchargeAdvice";

    public const string Notification = "notification";

    public const string GooglePayPayment = "googlePayPayment";

    public const string ApplePayPayment = "applePayPayment";

    public const string ApplePayPaymentSession = "applePayPaymentSession";

    public const string TotalAdjustment = "totalAdjustment";

    public const string Unknown = "unknown";

    public const string PartialCapture = "partialCapture";
}
