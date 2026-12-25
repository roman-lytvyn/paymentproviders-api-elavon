namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Indicates if terminal was unattended for soda machines, gas stations, etc</summary>
public static class CardholderActivatedTerminalType
{
    public const string NotApplicable = "notApplicable";

    public const string LimitedAmountTerminal = "limitedAmountTerminal";

    public const string AutomatedDispensingMachine = "automatedDispensingMachine";

    public const string SelfServiceTerminal = "selfServiceTerminal";

    public const string InFlightCommerce = "inFlightCommerce";

    public const string Internet = "internet";

    public const string Transponder = "transponder";

    public const string RemoteIndicator = "remoteIndicator";
}
