namespace PaymentProviders.Api.Elavon;

/// <summary>Headers of a single call.</summary>
public class ElavonRequestOptions
{
	/// <summary>Replaces the <c>Accept-Version</c> header of the client for this call.</summary>
	public int? ApiVersion { get; set; }
}
