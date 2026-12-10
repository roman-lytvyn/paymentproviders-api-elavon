using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PaymentMethodLinksService
{
    private readonly ElavonTransport _transport;

    internal PaymentMethodLinksService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Payment Method Links. Retrieves all Payment Method Links. Supported Filter: * account_eq_id * customReference_eq_string</summary>
    public Task<ElavonResponse<PagedListOfPaymentMethodLinks>> ListAsync(PaymentMethodLinksListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodLinksApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create PaymentMethodLink. Create a payment method link.</summary>
    public Task<ElavonResponse<PaymentMethodLink>> CreateAsync(PaymentMethodLinkInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodLinksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve PaymentMethodLink. Retrieve a payment method link resource by ID.</summary>
    public Task<ElavonResponse<PaymentMethodLink>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodLinksApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update PaymentMethodLink. Overwrite an existing payment method session with new information.</summary>
    public Task<ElavonResponse<PaymentMethodLink>> UpdateAsync(string id, PaymentMethodLink? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodLinksApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
