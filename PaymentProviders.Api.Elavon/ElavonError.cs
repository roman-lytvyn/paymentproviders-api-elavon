using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon;

/// <summary>The error Elavon returned.</summary>
public class ElavonError
{
	/// <summary>HTTP status of the answer.</summary>
	[JsonProperty("status")]
	public int? Status { get; set; }

	[JsonProperty("failures")]
	public List<ElavonFailure>? Failures { get; set; }

	/// <summary>Text of the answer when it is not an Elavon error.</summary>
	public string? Detail { get; set; }

	/// <summary>Code of the first failure.</summary>
	public string? Code => Failures?.FirstOrDefault()?.Code;

	public override string ToString()
	{
		if (Failures == null || Failures.Count == 0)
			return Detail ?? Status?.ToString() ?? "";
		return string.Join("; ", Failures.Select(failure => failure.ToString()));
	}
}

/// <summary>One reason a call was rejected.</summary>
public class ElavonFailure
{
	[JsonProperty("code")]
	public string? Code { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	/// <summary>Request field the failure is about, when there is one.</summary>
	[JsonProperty("field")]
	public string? Field { get; set; }

	public override string ToString() =>
		(Code + " " + Description).Trim() + (Field != null ? $" ({Field})" : "");
}
