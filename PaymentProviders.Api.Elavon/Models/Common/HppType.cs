namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Hosted payments page type indicates the type of hosted payments page for the payment session, defaults to fullPageRedirect</summary>
public static class HppType
{
    public const string FullPageRedirect = "fullPageRedirect";

    public const string Lightbox = "lightbox";

    public const string HostedPaymentFields = "hostedPaymentFields";

    public const string PaymentLink = "paymentLink";

    public const string NativeApp = "nativeApp";
}
