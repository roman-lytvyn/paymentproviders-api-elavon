using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

/// <summary>Paged list of ProcessorAccounts</summary>
public class PagedListOfProcessorAccounts
{
    /// <summary>PagedListOfProcessorAccounts Resource URL (Self link)</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>First page link</summary>
    [JsonProperty("first")]
    public string? First { get; set; }

    /// <summary>Next page link, null if no more items</summary>
    [JsonProperty("next")]
    public string? Next { get; set; }

    /// <summary>An opaque continuation token for this page, null for the first page</summary>
    [JsonProperty("pageToken")]
    public string? PageToken { get; set; }

    /// <summary>An opaque continuation token for the next page, null if no more items</summary>
    [JsonProperty("nextPageToken")]
    public string? NextPageToken { get; set; }

    /// <summary>Maximum number of items to return on this page, at least 1, and might be adjusted to a smaller value</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>The size of the items array for this page</summary>
    [JsonProperty("size")]
    public long? Size { get; set; }

    /// <summary>List of ProcessorAccounts</summary>
    [JsonProperty("items")]
    public List<ProcessorAccount>? Items { get; set; }
}
