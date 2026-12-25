using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class HostedACHPaymentsService
{
    private readonly ElavonTransport _transport;

    internal HostedACHPaymentsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create a hosted ACH payment. Creates a hosted ACH payment resource.</summary>
    public Task<ElavonResponse<HostedAchPayment>> CreateAsync(HostedAchPaymentInput request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedACHPaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Hosted ACH Payment resource. Retrieve a Hosted ACH Payment by resource ID.</summary>
    public Task<ElavonResponse<HostedAchPayment>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedACHPaymentsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
