using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace RevaliNow.Server.Requests;

public class GetPainIndicationsRequest
{
    [FromQuery]
    [DefaultValue(1)]
    public int PageNumber { get; set; } = 1;
    [FromQuery]
    [Range(0,100)]
    [DefaultValue(10)]
    public int PageSize { get; set; } = 10;
}