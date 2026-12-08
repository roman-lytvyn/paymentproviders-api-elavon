using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class StoredCardsService
{
    private readonly ElavonTransport _transport;

    internal StoredCardsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create StoredCard. Create a Stored Card resource.</summary>
    public Task<ElavonResponse<StoredCard>> CreateAsync(StoredCardInput request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StoredCardsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve StoredCard. Retrieve a stored card by resource ID.</summary>
    public Task<ElavonResponse<StoredCard>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StoredCardsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update StoredCard. Overwrite an existing stored card resource.</summary>
    public Task<ElavonResponse<StoredCard>> UpdateAsync(string id, StoredCardUpdate? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StoredCardsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete StoredCard. Delete a stored card resource.</summary>
    public Task<ElavonResponse> DeleteAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.StoredCardsApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));
}
