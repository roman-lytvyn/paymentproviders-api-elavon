using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PlanListsService
{
    private readonly ElavonTransport _transport;

    internal PlanListsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve PlanList.</summary>
    public Task<ElavonResponse<PlanList>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlanListsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve PlanLists.</summary>
    public Task<ElavonResponse<PagedListOfPlanLists>> ListAsync(PlanListsListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlanListsApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));
}
