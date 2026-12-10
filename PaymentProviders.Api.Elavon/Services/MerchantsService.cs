using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class MerchantsService
{
    private readonly ElavonTransport _transport;

    internal MerchantsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Merchants. Return the merchant based on the merchantAlias used to authenticate.</summary>
    public Task<ElavonResponse<PagedListOfMerchants>> ListAsync(MerchantsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Merchant. Retrieve a Merchant</summary>
    public Task<ElavonResponse<Merchant>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
