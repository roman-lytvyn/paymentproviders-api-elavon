using PaymentProviders.Api.Elavon.Services;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon;

public sealed partial class ElavonApiClient
{
    public AccountsService Accounts { get; private set; } = null!;

    public ApplePayPaymentSessionsService ApplePayPaymentSessions { get; private set; } = null!;

    public ApplePayPaymentsService ApplePayPayments { get; private set; } = null!;

    public BatchRequestProcessingService BatchRequestProcessing { get; private set; } = null!;

    public BatchesService Batches { get; private set; } = null!;

    public CardVerificationsService CardVerifications { get; private set; } = null!;

    public ForexAdvicesService ForexAdvices { get; private set; } = null!;

    public GooglePayPaymentsService GooglePayPayments { get; private set; } = null!;

    public HostedACHPaymentsService HostedACHPayments { get; private set; } = null!;

    public HostedCardsService HostedCards { get; private set; } = null!;

    public HsmCardsService HsmCards { get; private set; } = null!;

    public ManualBatchesService ManualBatches { get; private set; } = null!;

    public MerchantsService Merchants { get; private set; } = null!;

    public PlanListsService PlanLists { get; private set; } = null!;

    public NotificationsService Notifications { get; private set; } = null!;

    public OrdersService Orders { get; private set; } = null!;

    public PanTokensService PanTokens { get; private set; } = null!;

    public PaymentLinksService PaymentLinks { get; private set; } = null!;

    public PaymentLinkEventsService PaymentLinkEvents { get; private set; } = null!;

    public PaymentSessionsService PaymentSessions { get; private set; } = null!;

    public PazePaymentsService PazePayments { get; private set; } = null!;

    public PlansService Plans { get; private set; } = null!;

    public ProcessorAccountsService ProcessorAccounts { get; private set; } = null!;

    public PaymentMethodLinksService PaymentMethodLinks { get; private set; } = null!;

    public PaymentMethodSessionsService PaymentMethodSessions { get; private set; } = null!;

    public RefundSurchargeAdvicesService RefundSurchargeAdvices { get; private set; } = null!;

    public ShoppersService Shoppers { get; private set; } = null!;

    public StoredACHPaymentsService StoredACHPayments { get; private set; } = null!;

    public StoredCardsService StoredCards { get; private set; } = null!;

    public SubscriptionsService Subscriptions { get; private set; } = null!;

    public SurchargeAdvicesService SurchargeAdvices { get; private set; } = null!;

    public TerminalsService Terminals { get; private set; } = null!;

    public TransactionsService Transactions { get; private set; } = null!;

    public TotalAdjustmentsService TotalAdjustments { get; private set; } = null!;

    public PartialCapturesService PartialCaptures { get; private set; } = null!;

    public TotalAdjustmentSurchargeAdvicesService TotalAdjustmentSurchargeAdvices { get; private set; } = null!;

    private void CreateServices(ElavonTransport transport)
    {
        Accounts = new AccountsService(transport);
        ApplePayPaymentSessions = new ApplePayPaymentSessionsService(transport);
        ApplePayPayments = new ApplePayPaymentsService(transport);
        BatchRequestProcessing = new BatchRequestProcessingService(transport);
        Batches = new BatchesService(transport);
        CardVerifications = new CardVerificationsService(transport);
        ForexAdvices = new ForexAdvicesService(transport);
        GooglePayPayments = new GooglePayPaymentsService(transport);
        HostedACHPayments = new HostedACHPaymentsService(transport);
        HostedCards = new HostedCardsService(transport);
        HsmCards = new HsmCardsService(transport);
        ManualBatches = new ManualBatchesService(transport);
        Merchants = new MerchantsService(transport);
        PlanLists = new PlanListsService(transport);
        Notifications = new NotificationsService(transport);
        Orders = new OrdersService(transport);
        PanTokens = new PanTokensService(transport);
        PaymentLinks = new PaymentLinksService(transport);
        PaymentLinkEvents = new PaymentLinkEventsService(transport);
        PaymentSessions = new PaymentSessionsService(transport);
        PazePayments = new PazePaymentsService(transport);
        Plans = new PlansService(transport);
        ProcessorAccounts = new ProcessorAccountsService(transport);
        PaymentMethodLinks = new PaymentMethodLinksService(transport);
        PaymentMethodSessions = new PaymentMethodSessionsService(transport);
        RefundSurchargeAdvices = new RefundSurchargeAdvicesService(transport);
        Shoppers = new ShoppersService(transport);
        StoredACHPayments = new StoredACHPaymentsService(transport);
        StoredCards = new StoredCardsService(transport);
        Subscriptions = new SubscriptionsService(transport);
        SurchargeAdvices = new SurchargeAdvicesService(transport);
        Terminals = new TerminalsService(transport);
        Transactions = new TransactionsService(transport);
        TotalAdjustments = new TotalAdjustmentsService(transport);
        PartialCaptures = new PartialCapturesService(transport);
        TotalAdjustmentSurchargeAdvices = new TotalAdjustmentSurchargeAdvicesService(transport);
    }
}
