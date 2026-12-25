namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Provided by the API caller to help identify how the transaction is submitted, defaults to 'directApiCall'.</summary>
public static class Source
{
    public const string DirectApiCall = "directApiCall";

    public const string HppSubmitRedirect = "hppSubmitRedirect";

    public const string HppIframeLightbox = "hppIframeLightbox";

    public const string HppIframeEmbedded = "hppIframeEmbedded";

    public const string HppSdk = "hppSdk";

    public const string VirtualTerminal = "virtualTerminal";

    public const string GatewayRecurring = "gatewayRecurring";

    public const string PayByLink = "payByLink";

    public const string Monitoring = "monitoring";

    public const string HppFields = "hppFields";

    public const string PhysicalTerminal = "physicalTerminal";

    public const string Unknow = "unknow";

    public const string NativeApp = "nativeApp";
}
