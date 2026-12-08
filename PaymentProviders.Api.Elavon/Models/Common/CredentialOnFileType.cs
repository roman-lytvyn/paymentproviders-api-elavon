namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Credential on file type, used with cards in a wallet, if applicable. - *installment* - a series of scheduled transactions where a single purchase amount is divided into multiple fixed payments processed over a defined period of time (e.g. paying for a large purchase in several monthly installments) - *subscription* - a series of scheduled transactions with a fixed amount (e.g. monthly membership to access a service or application features) - *recurring* - a series of scheduled transactions with a variable amount (e.g. monthly payments to a utility company where the amount varies depending on usage) - *unscheduled* - for unscheduled transactions, such as when a cardholder makes unscheduled transactions using the same credentials or when a merchant may need to create unscheduled transactions using a customer's card stored on file.</summary>
public static class CredentialOnFileType
{
    public const string None = "none";

    public const string Installment = "installment";

    public const string Recurring = "recurring";

    public const string Subscription = "subscription";

    public const string Unscheduled = "unscheduled";
}
