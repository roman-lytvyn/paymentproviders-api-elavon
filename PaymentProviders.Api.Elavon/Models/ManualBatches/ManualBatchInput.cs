using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>A settlement batch. Transactions are captured into a batch and submitted together for settlement and subsequent funding.</summary>
public class ManualBatchInput
{
    /// <summary>Account Resource URL.</summary>
    [JsonProperty("account")]
    public string? Account { get; set; }

    /// <summary>Transactions to settle. You can specify the transaction ID or the full resource URL. If empty, marks all the account's eligible transactions for settlement.</summary>
    [JsonProperty("transactions")]
    public List<string>? Transactions { get; set; }

    /// <summary>Optional reference provided by the merchant</summary>
    [JsonProperty("customReference")]
    public string? CustomReference { get; set; }

    /// <summary>Custom fields, an object containing arbitrary string values. Field names and values must not exceed 64 and 1024 characters, respectively.</summary>
    [JsonProperty("customFields")]
    public Dictionary<string, string>? CustomFields { get; set; }
}
