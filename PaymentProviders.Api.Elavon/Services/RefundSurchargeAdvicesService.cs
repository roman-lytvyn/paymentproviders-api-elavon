using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class RefundSurchargeAdvicesService
{
    private readonly ElavonTransport _transport;

    internal RefundSurchargeAdvicesService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create RefundSurchargeAdvice. Create a refund surcharge advice.</summary>
    public Task<ElavonResponse<RefundSurchargeAdvice>> CreateAsync(RefundSurchargeAdviceInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundSurchargeAdvicesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve RefundSurchargeAdvice. Retrieve a refund surcharge advice resource by ID.</summary>
    public Task<ElavonResponse<RefundSurchargeAdvice>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundSurchargeAdvicesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
