using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class StoredACHPaymentsService
{
    private readonly ElavonTransport _transport;

    internal StoredACHPaymentsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create Stored ACH payment. Create a Stored ACH payment resource.</summary>
    public Task<ElavonResponse<StoredAchPayment>> CreateAsync(StoredAchPaymentInput request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StoredACHPaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve StoredAchPayment. Retrieve a stored ACH payment by resource ID.</summary>
    public Task<ElavonResponse<StoredAchPayment>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StoredACHPaymentsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update StoredAchPayment. Overwrite an existing stored ACH payment resource. Note that only achPayment.*accountName* can be updated.</summary>
    public Task<ElavonResponse<StoredAchPayment>> UpdateAsync(string id, StoredAchPayment? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.StoredACHPaymentsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete StoredAchPayment. Delete a stored ACH payment resource.</summary>
    public Task<ElavonResponse> DeleteAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.StoredACHPaymentsApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));
}
