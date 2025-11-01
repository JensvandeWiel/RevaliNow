using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.DTO;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = nameof(ApplicationRoles.Patient))]
public class AppointmentsController: ControllerBase
{
    private readonly ILogger<AppointmentsController> _logger;
    private ApplicationDbContext _context;
    private UserManager<ApplicationUser> _userManager;
    
    
    public AppointmentsController(ILogger<AppointmentsController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
    }
    
    
    [HttpGet("next")]
    public async Task<ActionResult<AppointmentDTO>> GetNextAppointment()
    {
        var userId = _userManager.GetUserId(User);
        var nextAppointment = await _context.Appointments
            .Where(a => a.PatientId == userId && a.Date > DateTime.UtcNow)
            .Where(a => a.Status == "Scheduled")
            .OrderBy(a => a.Date)
            .FirstOrDefaultAsync();

        if (nextAppointment == null)
        {
            return NotFound();
        }

        var appointmentDto = new AppointmentDTO
        {
            Id = nextAppointment.Id,
            Date = nextAppointment.Date,
            DurationInMinutes = nextAppointment.DurationInMinutes,
            AppointmentType = nextAppointment.AppointmentType,
            PatientId = nextAppointment.PatientId,
            RevalidationDoctorId = nextAppointment.RevalidationDoctorId,
            Status = nextAppointment.Status
        };

        return Ok(appointmentDto);
    }
}