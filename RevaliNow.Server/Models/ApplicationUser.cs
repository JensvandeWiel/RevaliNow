using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RevaliNow.Server.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(50)]
    [PersonalData]
    public string FirstName { get; set; }

    [Required]
    [StringLength(50)]
    [PersonalData]
    public string LastName { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [PersonalData]
    public DateTime BirthDate { get; set; }

    [Required]
    [StringLength(100)]
    [PersonalData]
    public string StreetName { get; set; }

    [Required]
    [PersonalData]
    public uint HouseNumber { get; set; }

    [StringLength(10)]
    [PersonalData]
    public string? HouseNumberSuffix { get; set; }

    [Required]
    public int OldId { get; set; }
    
    public ICollection<PainIndication> PainIndications { get; set; } = new List<PainIndication>();
    
    // Explicit join collections
    [JsonIgnore]
    public ICollection<PatientRevalidationDoctor> PatientsJoin { get; set; } = new List<PatientRevalidationDoctor>();
    [JsonIgnore]
    public ICollection<PatientRevalidationDoctor> RevalidationDoctorsJoin { get; set; } = new List<PatientRevalidationDoctor>();

    // Shortcut navigation: direct access to related users

    // Doctors assigned to this patient
    [NotMapped]
    public IEnumerable<ApplicationUser> RevalidationDoctors =>
        RevalidationDoctorsJoin.Select(prd => prd.RevalidationDoctor);

    // Patients assigned to this doctor
    [NotMapped]
    public IEnumerable<ApplicationUser> Patients =>
        PatientsJoin.Select(prd => prd.Patient);
}