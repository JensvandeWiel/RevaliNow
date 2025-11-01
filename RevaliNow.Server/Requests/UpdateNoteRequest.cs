using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace RevaliNow.Server.Requests;

public class CreateNoteRequest
{
    [Required]
    [StringLength(500, MinimumLength = 1)]
    public required string Content { get; set; }
}