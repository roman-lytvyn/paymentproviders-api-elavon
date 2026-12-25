using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class ApplePayPaymentSessionsService
{
    private readonly ElavonTransport _transport;

    internal ApplePayPaymentSessionsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create ApplePayPaymentSession. Create an Apple Pay payment session.</summary>
    public Task<ElavonResponse<ApplePayPaymentSession>> CreateAsync(ApplePayPaymentSessionInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ApplePayPaymentSessionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
