using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PartialCapturesService
{
    private readonly ElavonTransport _transport;

    internal PartialCapturesService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create partial capture. Capture and settle part of an existing authorized transaction.</summary>
    public Task<ElavonResponse<PartialCapture>> CreateAsync(PartialCapture request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PartialCapturesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve partial capture. Retrieve a partial capture resource by ID.</summary>
    public Task<ElavonResponse<PartialCapture>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PartialCapturesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
