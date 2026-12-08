using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class HostedCardsService
{
    private readonly ElavonTransport _transport;

    internal HostedCardsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create HostedCard. Creates a HostedCard resource.</summary>
    public Task<ElavonResponse<HostedCard>> CreateAsync(HostedCardInput request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedCardsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve HostedCard. Retrieve a hosted card resource by its resource ID.</summary>
    public Task<ElavonResponse<HostedCard>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedCardsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update HostedCard. Overwrite the details of an existing hosted card resource.</summary>
    public Task<ElavonResponse<HostedCard>> UpdateAsync(string id, HostedCard? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.HostedCardsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
