using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class GooglePayPaymentsService
{
    private readonly ElavonTransport _transport;

    internal GooglePayPaymentsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create GooglePayPayment. Create a Google Pay payment.</summary>
    public Task<ElavonResponse<GooglePayPayment>> CreateAsync(GooglePayPaymentInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GooglePayPaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve GooglePayPayment. Retrieve a Google Pay payment resource by ID.</summary>
    public Task<ElavonResponse<GooglePayPayment>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.GooglePayPaymentsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
