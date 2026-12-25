using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Card Details</summary>
public class Card
{
    /// <summary>Cardholder's full name</summary>
    [JsonProperty("holderName")]
    public string? HolderName { get; set; }

    /// <summary>Cardholder's personal account number (PAN), not returned</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Cardholder's personal account number (PAN) token, not returned</summary>
    [JsonProperty("panToken")]
    public ValueToken? PanToken { get; set; }

    /// <summary>Payment Account Reference (PAR). It is a desensitized, non-financial value. A single PAR exists throughout the life of a card account, and can link transactions across different channels and payment instruments. It allows a merchant to identify all transactions made on one credit or debit card account whether a personal account number (PAN), device PAN (DPAN), or network token was used. PAR is returned from the card network and issuer during authorization whether the transaction is authorized or declined. However, not all card schemes support PAR. Currently, it is returned for Visa, Mastercard, and Discover transactions. In addition, for a given scheme, some card types do not support PAR and is dependent on the issuing bank.</summary>
    [JsonProperty("paymentAccountReference")]
    public string? PaymentAccountReference { get; set; }

    /// <summary>Cardholder's personal account number (PAN) fingerprint</summary>
    [JsonProperty("panFingerprint")]
    public string? PanFingerprint { get; set; }

    /// <summary>Card's expiration month</summary>
    [JsonProperty("expirationMonth")]
    public long? ExpirationMonth { get; set; }

    /// <summary>Card's expiration year</summary>
    [JsonProperty("expirationYear")]
    public long? ExpirationYear { get; set; }

    /// <summary>Card's security code / CVC / CVV / CVD / CID, 3 or 4 digits, not returned and ignored if provided with a StoredCard</summary>
    [JsonProperty("securityCode")]
    public string? SecurityCode { get; set; }

    /// <summary>Cardholder's billing contact details</summary>
    [JsonProperty("billTo")]
    public Contact? BillTo { get; set; }

    /// <summary>Masked card number</summary>
    [JsonProperty("maskedNumber")]
    public string? MaskedNumber { get; set; }

    /// <summary>Last 4 digits of the card number</summary>
    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    /// <summary>Issuer/Bank identification number (IIN/BIN)</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>Scheme / Payment card network</summary>
    /// <seealso cref="CardScheme"/>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>Helps distinguish different brands for the same scheme</summary>
    /// <seealso cref="CardBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Funding source</summary>
    /// <seealso cref="CardFundingSource"/>
    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }

    /// <summary>Issuing bank</summary>
    [JsonProperty("issuingBank")]
    public string? IssuingBank { get; set; }

    /// <summary>Issuing country</summary>
    [JsonProperty("issuingCountry")]
    public string? IssuingCountry { get; set; }

    /// <summary>Issuer currency</summary>
    [JsonProperty("issuingCurrency")]
    public string? IssuingCurrency { get; set; }

    /// <summary>Is the card debit ?</summary>
    /// <seealso cref="TrueFalseOrUnknown"/>
    [JsonProperty("isDebit")]
    public string? IsDebit { get; set; }

    /// <summary>Is the account corporate ?</summary>
    /// <seealso cref="TrueFalseOrUnknown"/>
    [JsonProperty("isCorporate")]
    public string? IsCorporate { get; set; }

    /// <summary>Is DCC supported ?</summary>
    /// <seealso cref="TrueFalseOrUnknown"/>
    [JsonProperty("isDccAllowed")]
    public string? IsDccAllowed { get; set; }

    [JsonProperty("encryptedCard")]
    public EncryptedData? EncryptedCard { get; set; }

    [JsonProperty("encryptedPin")]
    public PinEncryptedData? EncryptedPin { get; set; }

    /// <summary>Apple Tap to Pay encrypted data</summary>
    [JsonProperty("appleTapToPay")]
    public AppleTapToPay? AppleTapToPay { get; set; }
}
