using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPaymentLinkEventsApi
{
    [Get("/payment-links/{id}/payment-link-events")]
    Task<ApiResponse<PagedListOfPaymentLinkEvents>> ListPaymentLinkEvents(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payment-link-events")]
    Task<ApiResponse<PaymentLinkEvent>> Create([Body] PaymentLinkEventInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payment-link-events/{id}")]
    Task<ApiResponse<PaymentLinkEvent>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
