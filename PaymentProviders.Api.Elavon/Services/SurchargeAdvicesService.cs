using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class SurchargeAdvicesService
{
    private readonly ElavonTransport _transport;

    internal SurchargeAdvicesService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create SurchargeAdvice. Create a surcharge advice.</summary>
    public Task<ElavonResponse<SurchargeAdvice>> CreateAsync(SurchargeAdviceInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SurchargeAdvicesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve SurchargeAdvice. Retrieve a surcharge advice resource by ID.</summary>
    public Task<ElavonResponse<SurchargeAdvice>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SurchargeAdvicesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
