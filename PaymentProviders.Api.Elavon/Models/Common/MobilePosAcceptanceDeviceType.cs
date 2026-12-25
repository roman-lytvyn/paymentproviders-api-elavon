namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Indicates attributes of the mobile device if it is used as a terminal.</summary>
public static class MobilePosAcceptanceDeviceType
{
    public const string NotApplicable = "notApplicable";

    public const string DedicatedMobileTerminalWithDongle = "dedicatedMobileTerminalWithDongle";

    public const string OffTheShelfMobileDevice = "offTheShelfMobileDevice";
}
