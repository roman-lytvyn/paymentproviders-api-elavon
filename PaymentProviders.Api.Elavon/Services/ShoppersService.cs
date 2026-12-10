using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class ShoppersService
{
    private readonly ElavonTransport _transport;

    internal ShoppersService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Shoppers. Retrieve a list of all shoppers. Supported Filter: * customReference_eq_string</summary>
    public Task<ElavonResponse<PagedListOfShoppers>> ListAsync(ShoppersListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ShoppersApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Shopper. Create a Shopper resource.</summary>
    public Task<ElavonResponse<Shopper>> CreateAsync(Shopper request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ShoppersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Shopper. Retrieve a Shopper by resource ID.</summary>
    public Task<ElavonResponse<Shopper>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ShoppersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Shopper. Overwrite an existing Shopper resource.</summary>
    public Task<ElavonResponse<Shopper>> UpdateAsync(string id, Shopper? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ShoppersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete Shopper. Delete a Shopper.</summary>
    public Task<ElavonResponse> DeleteAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ShoppersApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Shoppers StoredCards. Retrieve a list of Stored Cards associated with a Shopper.</summary>
    public Task<ElavonResponse<PagedListOfStoredCards>> ListStoredCardsAsync(string id, ShoppersListStoredCardsOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ShoppersApi.ListStoredCards(id, ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));
}
