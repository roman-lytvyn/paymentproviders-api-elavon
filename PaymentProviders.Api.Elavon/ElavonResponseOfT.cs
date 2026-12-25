namespace PaymentProviders.Api.Elavon;

/// <summary>The outcome of a Elavon call that answers with a body.</summary>
public class ElavonResponse<T> : ElavonResponse
{
	/// <summary>The parsed body of a successful call; empty when Elavon answered without one.</summary>
	public T? Value { get; set; }
}
