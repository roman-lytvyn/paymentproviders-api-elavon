namespace PaymentProviders.Api.Elavon.Models;

public static class AccountEntryMode
{
    public const string KeyEntered = "keyEntered";

    public const string MagneticStripe = "magneticStripe";

    public const string EmvContactless = "emvContactless";

    public const string EmvChip = "emvChip";

    public const string EmvChipWithCvv = "emvChipWithCvv";

    public const string EmvChipFallbackToMagneticStripe = "emvChipFallbackToMagneticStripe";

    public const string EmvContactlessFallbackToEmvChip = "emvContactlessFallbackToEmvChip";

    public const string EmvContactlessWithScaPin = "emvContactlessWithScaPin";
}
