using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class OrdersService
{
    private readonly ElavonTransport _transport;

    internal OrdersService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Orders. Retrieves all Orders. Supported Filter: * customReference_eq_string</summary>
    public Task<ElavonResponse<PagedListOfOrders>> ListAsync(OrdersListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Order. Creates an order.</summary>
    public Task<ElavonResponse<Order>> CreateAsync(OrderInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Order. Get an Order by resource ID.</summary>
    public Task<ElavonResponse<Order>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Order. Overwrite an existing Order.</summary>
    public Task<ElavonResponse<Order>> UpdateAsync(string id, Order? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
