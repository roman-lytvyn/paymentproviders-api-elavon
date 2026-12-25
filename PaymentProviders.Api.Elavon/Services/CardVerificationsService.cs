using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class CardVerificationsService
{
    private readonly ElavonTransport _transport;

    internal CardVerificationsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Create Card Verification. Creates Card Verification resource.</summary>
    public Task<ElavonResponse<CardVerification>> CreateAsync(CardVerification request, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardVerificationsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
