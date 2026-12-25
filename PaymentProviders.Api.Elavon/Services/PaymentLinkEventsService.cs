using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using PaymentProviders.Api.Elavon.Transport;

namespace PaymentProviders.Api.Elavon.Services;

public sealed partial class PaymentLinkEventsService
{
    private readonly ElavonTransport _transport;

    internal PaymentLinkEventsService(ElavonTransport transport) => _transport = transport;

    /// <summary>Retrieve PaymentLinks PaymentLinkEvents. Retrieve a list of Payment Link Events associated with a Payment Link.</summary>
    public Task<ElavonResponse<PagedListOfPaymentLinkEvents>> ListPaymentLinkEventsAsync(string id, PaymentLinkEventsListPaymentLinkEventsOptions? options = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinkEventsApi.ListPaymentLinkEvents(id, ElavonQuery.From(ElavonQueries.From(options)).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create PaymentLinkEvent. Create a Payment Link Event.</summary>
    public Task<ElavonResponse<PaymentLinkEvent>> CreateAsync(PaymentLinkEventInput? request = null, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinkEventsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve PaymentLinkEvent. Retrieve a Payment Link Event by ID.</summary>
    public Task<ElavonResponse<PaymentLinkEvent>> GetAsync(string id, ElavonRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinkEventsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
