using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PaymentLinksService
{
    private readonly ElavonTransport _transport;

    internal PaymentLinksService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve PaymentLinks. Get a list of Payment Links. Supported Filter: * account_eq_id * customReference_eq_string</summary>
    public Task<ElavonResponse<PagedListOfPaymentLinks>> ListAsync(PaymentLinksListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create PaymentLink. Create a Payment Link.</summary>
    public Task<ElavonResponse<PaymentLink>> CreateAsync(PaymentLinkInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve PaymentLink. Retrieve a Payment Link by ID.</summary>
    public Task<ElavonResponse<PaymentLink>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update PaymentLink. Overwrite an existing Payment Link.</summary>
    public Task<ElavonResponse<PaymentLink>> UpdateAsync(string id, PaymentLink? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
