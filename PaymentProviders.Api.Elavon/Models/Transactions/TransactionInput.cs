using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A payment transaction. Create a 'sale' transaction to take payment. Create a 'void' transaction and reference a parent 'sale' transaction to attempt to reverse a transaction that hasn't yet settled. If settled a 'refund' transaction should be created instead. Check the 'isAuthorized' field to see whether or not the transaction was authorized, regardless of type. If not authorized, check the 'failures' array to determine why.</summary>
public class TransactionInput
{
    /// <summary>Type of transaction, defaults to 'sale'</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
