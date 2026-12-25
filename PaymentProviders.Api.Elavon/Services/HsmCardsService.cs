using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class HsmCardsService
{
    private readonly ElavonTransport _transport;

    internal HsmCardsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create HsmCard. Creates a HsmCard resource.</summary>
    public Task<ElavonResponse<HsmCard>> CreateAsync(HsmCard request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HsmCardsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve HsmCard. Retrieve an hsm card resource by its resource ID.</summary>
    public Task<ElavonResponse<HsmCard>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HsmCardsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
