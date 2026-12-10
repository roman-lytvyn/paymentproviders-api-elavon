using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class TransactionsService
{
    private readonly ElavonTransport _transport;

    internal TransactionsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Transactions. Retrieve all Transactions. Supported Filters: * id_in_string * shopper_eq_id * subscription_eq_id * account_eq_id * isHeldForReview_eq_boolean * batch_eq_id * createdAt_ge|gt|le|lt_timestamp * type_ne|eq|in_string * orderReference_eq_string * paymentLink_eq_id * customReference_eq_string * card.last4_eq_string * paymentGroup_eq_id * terminal_eq_id * description_eq|like_string * total.amount_eq|ge|gt|le|lt_amount * card.holderName_eq|like_string * salesTax.amount_eq|ge|gt|le|lt_amount * tip.amount_eq|ge|gt|le|lt_amount * card.scheme_eq_string * paymentMethod_eq_string * paymentMethodOrigin_eq_string * createdBy_eq_string * state_in_string * parentTransaction_eq|is|isnot_id * doCapture_eq_boolean * isTotalAdjustable_eq_boolean * manualBatch_eq_id * customReportingData_eq_string * fundsTransfer_isnot_null * fundsTransfer_is_null * clientReference_eq_string</summary>
    public Task<ElavonResponse<PagedListOfTransactions>> ListAsync(TransactionsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Transaction. Create a Transaction.</summary>
    public Task<ElavonResponse<Transaction>> CreateAsync(TransactionInput request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Transaction. Retrieve a Transaction by ID.</summary>
    public Task<ElavonResponse<Transaction>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Transaction. Overwrite an existing Transaction.</summary>
    public Task<ElavonResponse<Transaction>> UpdateAsync(string id, Transaction? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create email receipt request. Create email receipt request for Transaction.</summary>
    public Task<ElavonResponse<EmailReceiptRequest>> CreateEmailReceiptRequestsAsync(string id, EmailReceiptRequest request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.CreateEmailReceiptRequests(id, request, _transport.Headers(requestOptions), cancellationToken));
}
