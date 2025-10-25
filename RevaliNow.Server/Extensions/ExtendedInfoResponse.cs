using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;

namespace RevaliNow.Server.Extensions;

public class ExtendedInfoResponse
{
    /// <summary>
    /// The ID of the authenticated user.
    /// </summary>
    public required string Id { get; init; }
    
    /// <summary>
    /// The email address associated with the authenticated user.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// Indicates whether or not the <see cref="Email"/> has been confirmed yet.
    /// </summary>
    public required bool IsEmailConfirmed { get; init; }

    /// <summary>
    /// The patient's first name (Voornaam).
    /// </summary>
    public required string FirstName { get; init; }

    /// <summary>
    /// The patient's last name (Achternaam).
    /// </summary>
    public required string LastName { get; init; }

    /// <summary>
    /// The patient's date of birth (Geboortedatum).
    /// </summary>
    public required DateTime BirthDate { get; init; }

    /// <summary>
    /// Street name portion of the address (Adres street part).
    /// </summary>
    public required string StreetName { get; init; }

    /// <summary>
    /// House number (unsigned integer).
    /// </summary>
    public required uint HouseNumber { get; init; }

    /// <summary>
    /// Optional house number suffix (e.g. A, bis).
    /// </summary>
    public required string? HouseNumberSuffix { get; init; }

    /// <summary>
    /// Phone number (Telefoonnummer).
    /// </summary>
    public required string PhoneNumber { get; init; }

    /// <summary>
    /// The original ID from the spreadsheet (OldId). This is optional on responses.
    /// </summary>
    public required int? OldId { get; init; }

    /// <summary>
    /// Roles assigned to the user.
    /// </summary>
    public required IEnumerable<string> Roles { get; init; }
}