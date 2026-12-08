using System;
using System.Net.Http;
using PaymentProviders.Api.Elavon.Services.Api;
using Refit;

namespace PaymentProviders.Api.Elavon.Transport;

internal sealed partial class ElavonTransport
{
    internal IElavonAccountsApi AccountsApi { get; private set; } = null!;
    internal IElavonApplePayPaymentSessionsApi ApplePayPaymentSessionsApi { get; private set; } = null!;
    internal IElavonApplePayPaymentsApi ApplePayPaymentsApi { get; private set; } = null!;
    internal IElavonBatchRequestProcessingApi BatchRequestProcessingApi { get; private set; } = null!;
    internal IElavonBatchesApi BatchesApi { get; private set; } = null!;
    internal IElavonCardVerificationsApi CardVerificationsApi { get; private set; } = null!;
    internal IElavonForexAdvicesApi ForexAdvicesApi { get; private set; } = null!;
    internal IElavonGooglePayPaymentsApi GooglePayPaymentsApi { get; private set; } = null!;
    internal IElavonHostedACHPaymentsApi HostedACHPaymentsApi { get; private set; } = null!;
    internal IElavonHostedCardsApi HostedCardsApi { get; private set; } = null!;
    internal IElavonHsmCardsApi HsmCardsApi { get; private set; } = null!;
    internal IElavonManualBatchesApi ManualBatchesApi { get; private set; } = null!;
    internal IElavonMerchantsApi MerchantsApi { get; private set; } = null!;
    internal IElavonPlanListsApi PlanListsApi { get; private set; } = null!;
    internal IElavonNotificationsApi NotificationsApi { get; private set; } = null!;
    internal IElavonOrdersApi OrdersApi { get; private set; } = null!;
    internal IElavonPanTokensApi PanTokensApi { get; private set; } = null!;
    internal IElavonPaymentLinksApi PaymentLinksApi { get; private set; } = null!;
    internal IElavonPaymentLinkEventsApi PaymentLinkEventsApi { get; private set; } = null!;
    internal IElavonPaymentSessionsApi PaymentSessionsApi { get; private set; } = null!;
    internal IElavonPazePaymentsApi PazePaymentsApi { get; private set; } = null!;
    internal IElavonPlansApi PlansApi { get; private set; } = null!;
    internal IElavonProcessorAccountsApi ProcessorAccountsApi { get; private set; } = null!;
    internal IElavonPaymentMethodLinksApi PaymentMethodLinksApi { get; private set; } = null!;
    internal IElavonPaymentMethodSessionsApi PaymentMethodSessionsApi { get; private set; } = null!;
    internal IElavonRefundSurchargeAdvicesApi RefundSurchargeAdvicesApi { get; private set; } = null!;
    internal IElavonShoppersApi ShoppersApi { get; private set; } = null!;
    internal IElavonStoredACHPaymentsApi StoredACHPaymentsApi { get; private set; } = null!;
    internal IElavonStoredCardsApi StoredCardsApi { get; private set; } = null!;
    internal IElavonSubscriptionsApi SubscriptionsApi { get; private set; } = null!;
    internal IElavonSurchargeAdvicesApi SurchargeAdvicesApi { get; private set; } = null!;
    internal IElavonTerminalsApi TerminalsApi { get; private set; } = null!;
    internal IElavonTransactionsApi TransactionsApi { get; private set; } = null!;
    internal IElavonTotalAdjustmentsApi TotalAdjustmentsApi { get; private set; } = null!;
    internal IElavonPartialCapturesApi PartialCapturesApi { get; private set; } = null!;
    internal IElavonTotalAdjustmentSurchargeAdvicesApi TotalAdjustmentSurchargeAdvicesApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        AccountsApi = RestService.For<IElavonAccountsApi>(client("default"), refitSettings);
        ApplePayPaymentSessionsApi = RestService.For<IElavonApplePayPaymentSessionsApi>(client("default"), refitSettings);
        ApplePayPaymentsApi = RestService.For<IElavonApplePayPaymentsApi>(client("default"), refitSettings);
        BatchRequestProcessingApi = RestService.For<IElavonBatchRequestProcessingApi>(client("default"), refitSettings);
        BatchesApi = RestService.For<IElavonBatchesApi>(client("default"), refitSettings);
        CardVerificationsApi = RestService.For<IElavonCardVerificationsApi>(client("default"), refitSettings);
        ForexAdvicesApi = RestService.For<IElavonForexAdvicesApi>(client("default"), refitSettings);
        GooglePayPaymentsApi = RestService.For<IElavonGooglePayPaymentsApi>(client("default"), refitSettings);
        HostedACHPaymentsApi = RestService.For<IElavonHostedACHPaymentsApi>(client("default"), refitSettings);
        HostedCardsApi = RestService.For<IElavonHostedCardsApi>(client("default"), refitSettings);
        HsmCardsApi = RestService.For<IElavonHsmCardsApi>(client("default"), refitSettings);
        ManualBatchesApi = RestService.For<IElavonManualBatchesApi>(client("default"), refitSettings);
        MerchantsApi = RestService.For<IElavonMerchantsApi>(client("default"), refitSettings);
        PlanListsApi = RestService.For<IElavonPlanListsApi>(client("default"), refitSettings);
        NotificationsApi = RestService.For<IElavonNotificationsApi>(client("default"), refitSettings);
        OrdersApi = RestService.For<IElavonOrdersApi>(client("default"), refitSettings);
        PanTokensApi = RestService.For<IElavonPanTokensApi>(client("default"), refitSettings);
        PaymentLinksApi = RestService.For<IElavonPaymentLinksApi>(client("default"), refitSettings);
        PaymentLinkEventsApi = RestService.For<IElavonPaymentLinkEventsApi>(client("default"), refitSettings);
        PaymentSessionsApi = RestService.For<IElavonPaymentSessionsApi>(client("default"), refitSettings);
        PazePaymentsApi = RestService.For<IElavonPazePaymentsApi>(client("default"), refitSettings);
        PlansApi = RestService.For<IElavonPlansApi>(client("default"), refitSettings);
        ProcessorAccountsApi = RestService.For<IElavonProcessorAccountsApi>(client("default"), refitSettings);
        PaymentMethodLinksApi = RestService.For<IElavonPaymentMethodLinksApi>(client("default"), refitSettings);
        PaymentMethodSessionsApi = RestService.For<IElavonPaymentMethodSessionsApi>(client("default"), refitSettings);
        RefundSurchargeAdvicesApi = RestService.For<IElavonRefundSurchargeAdvicesApi>(client("default"), refitSettings);
        ShoppersApi = RestService.For<IElavonShoppersApi>(client("default"), refitSettings);
        StoredACHPaymentsApi = RestService.For<IElavonStoredACHPaymentsApi>(client("default"), refitSettings);
        StoredCardsApi = RestService.For<IElavonStoredCardsApi>(client("default"), refitSettings);
        SubscriptionsApi = RestService.For<IElavonSubscriptionsApi>(client("default"), refitSettings);
        SurchargeAdvicesApi = RestService.For<IElavonSurchargeAdvicesApi>(client("default"), refitSettings);
        TerminalsApi = RestService.For<IElavonTerminalsApi>(client("default"), refitSettings);
        TransactionsApi = RestService.For<IElavonTransactionsApi>(client("default"), refitSettings);
        TotalAdjustmentsApi = RestService.For<IElavonTotalAdjustmentsApi>(client("default"), refitSettings);
        PartialCapturesApi = RestService.For<IElavonPartialCapturesApi>(client("default"), refitSettings);
        TotalAdjustmentSurchargeAdvicesApi = RestService.For<IElavonTotalAdjustmentSurchargeAdvicesApi>(client("default"), refitSettings);
    }
}
