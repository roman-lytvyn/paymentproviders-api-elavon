using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class TotalAdjustmentSurchargeAdvicesService
{
    private readonly ElavonTransport _transport;

    internal TotalAdjustmentSurchargeAdvicesService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create total adjustment surcharge advice.</summary>
    public Task<ElavonResponse<TotalAdjustmentSurchargeAdvice>> CreateAsync(TotalAdjustmentSurchargeAdvice request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TotalAdjustmentSurchargeAdvicesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve total adjustment surcharge advice details. Retrieve TotalAdjustmentSurchargeAdvice resource by ID.</summary>
    public Task<ElavonResponse<TotalAdjustmentSurchargeAdvice>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TotalAdjustmentSurchargeAdvicesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
