using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class SubscriptionsService
{
    private readonly ElavonTransport _transport;

    internal SubscriptionsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Subscriptions. Retrieve all subscriptions. Supported Filter: * customReference_eq_string</summary>
    public Task<ElavonResponse<PagedListOfSubscriptions>> ListAsync(SubscriptionsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Subscription. Create a subscription for a customer. The subscription will generate recurring payments based on timing and amount details from a plan and using a specific stored card for the payment.</summary>
    public Task<ElavonResponse<Subscription>> CreateAsync(SubscriptionInput request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Subscription. Retrieve a subscription by resource ID.</summary>
    public Task<ElavonResponse<Subscription>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Subscription. Overwrite an existing subscription resource.</summary>
    public Task<ElavonResponse<Subscription>> UpdateAsync(string id, Subscription? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
