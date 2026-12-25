using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class ApplePayPaymentsService
{
    private readonly ElavonTransport _transport;

    internal ApplePayPaymentsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create ApplePayPayment. Create an Apple Pay payment.</summary>
    public Task<ElavonResponse<ApplePayPayment>> CreateAsync(ApplePayPaymentInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayPaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve ApplePayPayment. Retrieve an Apple Pay payment resource by ID.</summary>
    public Task<ElavonResponse<ApplePayPayment>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayPaymentsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
