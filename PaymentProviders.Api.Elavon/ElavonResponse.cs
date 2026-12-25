using System.Net;

namespace PaymentProviders.Api.Elavon;

/// <summary>The outcome of one Elavon call. API errors are returned here, not thrown.</summary>
public partial class ElavonResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Elavon returned, when the call failed.</summary>
	public ElavonError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
