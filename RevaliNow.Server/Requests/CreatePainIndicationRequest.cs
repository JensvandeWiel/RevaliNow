using System.ComponentModel.DataAnnotations;

namespace RevaliNow.Server.Requests;

public class CreatePainIndicationRequest
{
    [Range(0, 10, ErrorMessage = "PainLevel must be between 0 and 10")]
    public int PainLevel { get; set; }

    [StringLength(250)]
    public string? Explanation { get; set; }
}

