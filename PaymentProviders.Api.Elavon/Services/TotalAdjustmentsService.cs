using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class TotalAdjustmentsService
{
    private readonly ElavonTransport _transport;

    internal TotalAdjustmentsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve Total Adjustments. Retrieve all adjustments</summary>
    public Task<ElavonResponse<PagedListOfTotalAdjustments>> ListTotalAdjustmentsAsync(string id, TotalAdjustmentsListTotalAdjustmentsOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TotalAdjustmentsApi.ListTotalAdjustments(id, ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create total adjustment. Adjust the transaction's total/tip amount.</summary>
    public Task<ElavonResponse<TotalAdjustment>> CreateAsync(TotalAdjustmentInput request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TotalAdjustmentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve Total Adjustment details. Retrieve TotalAdjustment resource by ID.</summary>
    public Task<ElavonResponse<TotalAdjustment>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TotalAdjustmentsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
