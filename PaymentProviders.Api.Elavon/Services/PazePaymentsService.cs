using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PazePaymentsService
{
    private readonly ElavonTransport _transport;

    internal PazePaymentsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create PazePayment. Create a Paze payment.</summary>
    public Task<ElavonResponse<PazePayment>> CreateAsync(PazePaymentInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PazePaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve PazePayment. Retrieve a Paze payment resource by ID.</summary>
    public Task<ElavonResponse<PazePayment>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PazePaymentsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
