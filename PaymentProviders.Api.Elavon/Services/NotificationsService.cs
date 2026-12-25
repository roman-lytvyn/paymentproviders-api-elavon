using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class NotificationsService
{
    private readonly ElavonTransport _transport;

    internal NotificationsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Notification.</summary>
    public Task<ElavonResponse<Notification>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.NotificationsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Notifications. Get a list of Notifications. Supported Filter: * createdAt_ge|gt|le|lt_timestamp</summary>
    public Task<ElavonResponse<PagedListOfNotifications>> ListAsync(NotificationsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.NotificationsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));
}
