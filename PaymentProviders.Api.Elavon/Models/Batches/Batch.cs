using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A settlement batch. Transactions are captured into a batch and submitted together for settlement and subsequent funding. Cannot be updated.</summary>
public class Batch
{
    /// <summary>Batch Resource URL (self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>Batch Resource ID assigned by server.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Creation timestamp</summary>
    [JsonProperty("createdAt")]
    public string? CreatedAt { get; set; }

    /// <summary>Modification timestamp</summary>
    [JsonProperty("modifiedAt")]
    public string? ModifiedAt { get; set; }

    /// <summary>Merchant Resource URL</summary>
    [JsonProperty("merchant")]
    public string? Merchant { get; set; }

    /// <summary>ProcessorAccount Resource URL</summary>
    [JsonProperty("processorAccount")]
    public string? ProcessorAccount { get; set; }

    /// <summary>Terminal Resource URL</summary>
    [JsonProperty("terminal")]
    public string? Terminal { get; set; }

    /// <summary>Account Resource URL</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Reference assigned by the processor</summary>
    [JsonProperty("processorReference")]
    public string? ProcessorReference { get; set; }

    /// <summary>State of a batch</summary>
    /// <seealso cref="BatchState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Credits</summary>
    [JsonProperty("credits")]
    public CountAndTotal? Credits { get; set; }

    /// <summary>Debits</summary>
    [JsonProperty("debits")]
    public CountAndTotal? Debits { get; set; }

    /// <summary>Net, credits minus debits</summary>
    [JsonProperty("net")]
    public CountAndTotal? Net { get; set; }
}
