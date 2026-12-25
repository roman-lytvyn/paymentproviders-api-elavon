using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Elavon.Models;

public class Lodging
{
    [JsonProperty("folioReference")]
    public string? FolioReference { get; set; }

    /// <summary>Program code</summary>
    /// <seealso cref="ProgramCode"/>
    [JsonProperty("programCode")]
    public string? ProgramCode { get; set; }

    /// <summary>Arrival date</summary>
    [JsonProperty("arrivalDate")]
    public string? ArrivalDate { get; set; }

    /// <summary>Departure date</summary>
    [JsonProperty("departureDate")]
    public string? DepartureDate { get; set; }

    /// <summary>Duration of stay</summary>
    [JsonProperty("durationOfStay")]
    public long? DurationOfStay { get; set; }

    /// <summary>Duration of stay</summary>
    [JsonProperty("roomNumber")]
    public string? RoomNumber { get; set; }

    /// <summary>Room rate. Must be a non-negative value.</summary>
    [JsonProperty("roomRate")]
    public AmountAndCurrency? RoomRate { get; set; }

    /// <summary>Employee reference</summary>
    [JsonProperty("employeeReference")]
    public string? EmployeeReference { get; set; }

    /// <summary>Ticket reference</summary>
    [JsonProperty("ticketReference")]
    public string? TicketReference { get; set; }

    /// <summary>Guest name</summary>
    [JsonProperty("guestName")]
    public string? GuestName { get; set; }

    /// <summary>Extra Charges Total must be non-negative.</summary>
    [JsonProperty("extraChargesTotal")]
    public AmountAndCurrency? ExtraChargesTotal { get; set; }

    /// <summary>List of extra charges. Total must be non-negative.</summary>
    [JsonProperty("extraCharges")]
    public List<LodgingExtraCharge>? ExtraCharges { get; set; }
}
