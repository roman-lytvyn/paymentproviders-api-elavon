using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Elavon.Models;
using Refit;

namespace PaymentProviders.Api.Elavon.Services.Api;

internal interface IElavonPaymentLinksApi
{
    [Get("/payment-links")]
    Task<ApiResponse<PagedListOfPaymentLinks>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payment-links")]
    Task<ApiResponse<PaymentLink>> Create([Body] PaymentLinkInput? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payment-links/{id}")]
    Task<ApiResponse<PaymentLink>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/payment-links/{id}")]
    Task<ApiResponse<PaymentLink>> Update(string id, [Body] PaymentLink? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
