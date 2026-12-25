using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PaymentMethodSessionsService
{
    private readonly ElavonTransport _transport;

    internal PaymentMethodSessionsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Payment Method Sessions. Retrieves all Payment Method Sessions. Supported Filter: * paymentMethodLink_eq_id * customReference_eq_string</summary>
    public Task<ElavonResponse<PagedListOfPaymentMethodSessions>> ListAsync(PaymentMethodSessionsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodSessionsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create PaymentMethodSession. Create a payment method session.</summary>
    public Task<ElavonResponse<PaymentMethodSessionInput>> CreateAsync(PaymentMethodSessionInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodSessionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve PaymentMethodSession. Retrieve a payment method session resource by ID.</summary>
    public Task<ElavonResponse<PaymentMethodSession>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodSessionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update PaymentMethodSession. Overwrite an existing payment method session with new information.</summary>
    public Task<ElavonResponse<PaymentMethodSession>> UpdateAsync(string id, PaymentMethodSession? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodSessionsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
