namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Funding transaction type</summary>
public static class FundingTransactionType
{
    public const string FundsTransfer = "fundsTransfer";

    public const string AccountToAccount = "accountToAccount";

    public const string PersonToPersonTransferToCardAccount = "personToPersonTransferToCardAccount";

    public const string AgentCashOut = "agentCashOut";

    public const string PaymentOfOwnCreditCardBill = "paymentOfOwnCreditCardBill";

    public const string TransferToOwnStagedDigitalWalletAccount = "transferToOwnStagedDigitalWalletAccount";

    public const string TransferToOwnDebitOrPrepaidAccount = "transferToOwnDebitOrPrepaidAccount";

    public const string GeneralBusinessToBusinessTransfer = "generalBusinessToBusinessTransfer";

    public const string LiquidAssets = "liquidAssets";
}
