using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class CardVerification
{
    /// <summary>CardVerification Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Card Verification Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ProcessorAccount Resource URL</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }

    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Card information</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>HsmCard Resource URL.</summary>
    [JsonProperty("hsmCard")]
    public string? HsmCard { get; set; }

    /// <summary>The type of interaction with the shopper that generated this payment session. - ecommerce : The shopper generated this transaction with an ecommerce interaction. - mailOrder : The shopper generated this transaction with a mail order. - telephoneOrder : The shopper generated this transaction with a telephone Order. - merchantInitiated : A merchant generated this transaction without shopper involvement. - inPerson : The shopper generated the transaction in-person with a physical payment method (e.g. POS terminal).</summary>
    /// <seealso cref="ShopperInteraction"/>
    [JsonProperty("shopperInteraction")]
    public string? ShopperInteraction { get; set; }

    /// <summary>Credential on file type, used with cards in a wallet, if applicable. - *installment* - a series of scheduled transactions where a single purchase amount is divided into multiple fixed payments processed over a defined period of time (e.g. paying for a large purchase in several monthly installments) - *subscription* - a series of scheduled transactions with a fixed amount (e.g. monthly membership to access a service or application features) - *recurring* - a series of scheduled transactions with a variable amount (e.g. monthly payments to a utility company where the amount varies depending on usage) - *unscheduled* - for unscheduled transactions, such as when a cardholder makes unscheduled transactions using the same credentials or when a merchant may need to create unscheduled transactions using a customer's card stored on file.</summary>
    /// <seealso cref="CredentialOnFileType"/>
    [JsonProperty("credentialOnFileType")]
    public string? CredentialOnFileType { get; set; }

    /// <summary>Value returned from processor if credential on file type is specified. Should be provided on future transactions.</summary>
    [JsonProperty("credentialOnFileData")]
    public string? CredentialOnFileData { get; set; }

    /// <summary>Reference assigned by the card scheme. Returned by the processor when available and provided for reference purposes.</summary>
    [JsonProperty("schemeReference")]
    public string? SchemeReference { get; set; }

    /// <summary>Verification results if doVerify was true.</summary>
    [JsonProperty("verificationResults")]
    public VerificationResults? VerificationResults { get; set; }

    /// <summary>Is the card verified?</summary>
    [JsonProperty("isVerified")]
    public bool? IsVerified { get; set; }

    /// <summary>Failure details, if the card was not verified.</summary>
    [JsonProperty("failures")]
    public List<Failure>? Failures { get; set; }

    /// <summary>Optional reference provided by the merchant.</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }
}
