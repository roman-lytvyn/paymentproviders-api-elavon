using System.Net;

namespace PaymentProviders.Api.Elavon.Transport;

internal sealed partial class ElavonTransport
{
	public IDictionary<string, string> Headers(ElavonRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (requestOptions?.ApiVersion != null)
			headers["Accept-Version"] = requestOptions.ApiVersion.Value.ToString();
		return headers;
	}

	private static ElavonError ParseError(string? body, HttpStatusCode status)
	{
		var json = ReadObject(body);
		if (json == null || json["failures"] == null)
			return new ElavonError { Status = (int)status, Detail = string.IsNullOrWhiteSpace(body) ? status.ToString() : body };

		var error = json.ToObject<ElavonError>(Newtonsoft.Json.JsonSerializer.Create(JsonSettings)) ?? new ElavonError();
		error.Status ??= (int)status;
		return error;
	}

	private static ElavonError Unreadable(string message) => new() { Detail = message };
}
