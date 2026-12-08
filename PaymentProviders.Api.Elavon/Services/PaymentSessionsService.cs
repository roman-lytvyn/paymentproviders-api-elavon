using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PaymentSessionsService
{
    private readonly ElavonTransport _transport;

    internal PaymentSessionsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create PaymentSession. Create a payment session.</summary>
    public Task<ElavonResponse<PaymentSession>> CreateAsync(PaymentSessionInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentSessionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve PaymentSession. Retrieve a payment session resource by ID. Supported Filters: * paymentLink_eq_id * customReference_eq_string</summary>
    public Task<ElavonResponse<PaymentSession>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentSessionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update PaymentSession. Overwrite an existing payment session with new information.</summary>
    public Task<ElavonResponse<PaymentSession>> UpdateAsync(string id, PaymentSession? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentSessionsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
