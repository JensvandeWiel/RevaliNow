using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace RevaliNow.Server.Requests;

public class GetAllAssignedExercisesRequest: BasePaginatedRequest
{
    [FromQuery]
    [StringLength(50)]
    public string? Status { get; set; }
}

