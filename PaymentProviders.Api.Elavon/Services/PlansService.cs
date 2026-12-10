using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PlansService
{
    private readonly ElavonTransport _transport;

    internal PlansService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Plans. Retrieve all Plans. Supported Filter: * customReference_eq_string</summary>
    public Task<ElavonResponse<PagedListOfPlans>> ListAsync(PlansListOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.List(ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Plan. Creates a Plan.</summary>
    public Task<ElavonResponse<Plan>> CreateAsync(PlanInput request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Plan. Retrieve a Plan by resource ID.</summary>
    public Task<ElavonResponse<Plan>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Plan. Overwrite an existing Plan.</summary>
    public Task<ElavonResponse<Plan>> UpdateAsync(string id, Plan? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete Plan. Delete a Plan.</summary>
    public Task<ElavonResponse> DeleteAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PlansApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));
}
