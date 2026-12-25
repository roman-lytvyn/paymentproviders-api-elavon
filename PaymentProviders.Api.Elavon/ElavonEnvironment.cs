namespace PaymentProviders.Api.Elavon;

/// <summary>Where the client sends its calls.</summary>
public static class ElavonEnvironment
{
	/// <summary>Sandbox; payments made there are not real.</summary>
	public const string Sandbox = "sandbox";

	/// <summary>Live gateway.</summary>
	public const string Live = "live";
}
